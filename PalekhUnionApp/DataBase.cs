using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PalekhUnionApp
{
    internal class DataBase
    {
        // Укажите ваш экземпляр SQL Server
        private readonly string _connectionString =
            @"Data Source=.\LOCAL;Initial Catalog=PalekhUnionDB;Integrated Security=True;TrustServerCertificate=True;";

        public User Authenticate(string login)
        {
            const string query = @"
                SELECT u.UserId, u.LastName, u.FirstName, u.MiddleName, u.Login, r.RoleName
                FROM Users u
                JOIN Roles r ON r.RoleId = u.RoleId
                WHERE u.Login = @login";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            LastName = reader["LastName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            MiddleName = reader["MiddleName"] == DBNull.Value ? "" : reader["MiddleName"].ToString(),
                            Login = reader["Login"].ToString(),
                            RoleName = reader["RoleName"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public List<string> GetCategories()
        {
            var list = new List<string> { "Все категории" };
            const string query = "SELECT CategoryName FROM Categories ORDER BY CategoryName";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(reader["CategoryName"].ToString());
                }
            }
            return list;
        }

        public List<Product> GetProducts(string search = "", string category = "Все категории", string sort = "По умолчанию")
        {
            var products = new List<Product>();
            string orderBy = "p.ProductName";
            if (sort == "Цена: по возрастанию") orderBy = "p.Price ASC";
            else if (sort == "Цена: по убыванию") orderBy = "p.Price DESC";

            string query = $@"
                SELECT p.ProductId, p.ProductName, p.Manufacturer, c.CategoryName, s.SubcategoryName,
                       p.Composition, p.Description, p.ImagePath, p.Price,
                       ISNULL(SUM(pi.Quantity), 0) AS TotalQuantity
                FROM Products p
                JOIN Categories c ON c.CategoryId = p.CategoryId
                JOIN Subcategories s ON s.SubcategoryId = p.SubcategoryId
                LEFT JOIN ProductItems pi ON pi.ProductId = p.ProductId
                WHERE (LOWER(p.ProductName) LIKE @search OR LOWER(ISNULL(p.Description, N'')) LIKE @search)
                  AND (@cat = N'Все категории' OR c.CategoryName = @cat)
                GROUP BY p.ProductId, p.ProductName, p.Manufacturer, c.CategoryName, s.SubcategoryName,
                         p.Composition, p.Description, p.ImagePath, p.Price
                ORDER BY {orderBy}";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@search", "%" + (search ?? "").ToLower() + "%");
                cmd.Parameters.AddWithValue("@cat", string.IsNullOrEmpty(category) ? "Все категории" : category);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            ProductName = reader["ProductName"].ToString(),
                            Manufacturer = reader["Manufacturer"].ToString(),
                            CategoryName = reader["CategoryName"].ToString(),
                            SubcategoryName = reader["SubcategoryName"].ToString(),
                            Composition = reader["Composition"] == DBNull.Value ? "" : reader["Composition"].ToString(),
                            Description = reader["Description"] == DBNull.Value ? "" : reader["Description"].ToString(),
                            ImagePath = reader["ImagePath"] == DBNull.Value ? null : reader["ImagePath"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            TotalQuantity = Convert.ToInt32(reader["TotalQuantity"])
                        });
                    }
                }
            }
            return products;
        }

        public List<ProductItem> GetProductItems(int productId, bool onlyAvailable = true)
        {
            var items = new List<ProductItem>();
            string query = @"
                SELECT pi.ProductItemId, pi.ProductId, pi.SizeId, s.SizeValue, s.SizeType, pi.Quantity
                FROM ProductItems pi
                JOIN Sizes s ON s.SizeId = pi.SizeId
                WHERE pi.ProductId = @pid " + (onlyAvailable ? "AND pi.Quantity > 0 " : "") +
                "ORDER BY s.SizeValue";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@pid", productId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new ProductItem
                        {
                            ProductItemId = Convert.ToInt32(reader["ProductItemId"]),
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            SizeId = Convert.ToInt32(reader["SizeId"]),
                            SizeValue = reader["SizeValue"].ToString(),
                            SizeType = reader["SizeType"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"])
                        });
                    }
                }
            }
            return items;
        }

        public List<Client> GetClients()
        {
            var list = new List<Client>();
            const string query = "SELECT ClientId, LastName, FirstName, MiddleName FROM Clients ORDER BY LastName, FirstName";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Client
                        {
                            ClientId = Convert.ToInt32(reader["ClientId"]),
                            LastName = reader["LastName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            MiddleName = reader["MiddleName"] == DBNull.Value ? "" : reader["MiddleName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void AddOrder(DateTime orderDate, int clientId, List<CartItem> items)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Генерация следующего номера ORD-NNN
                        string getMax = "SELECT ISNULL(MAX(OrderId), 0) + 1 FROM Orders";
                        int nextNum;
                        using (var cmd = new SqlCommand(getMax, conn, tx))
                            nextNum = Convert.ToInt32(cmd.ExecuteScalar());

                        string orderNumber = $"ORD-{nextNum:D3}";

                        int orderId;
                        const string insertOrder = @"
                            INSERT INTO Orders (OrderNumber, OrderDate, ClientId)
                            OUTPUT INSERTED.OrderId
                            VALUES (@num, @dt, @cid)";
                        using (var cmd = new SqlCommand(insertOrder, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@num", orderNumber);
                            cmd.Parameters.AddWithValue("@dt", orderDate.Date);
                            cmd.Parameters.AddWithValue("@cid", clientId);
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var item in items)
                        {
                            const string checkQty = "SELECT Quantity FROM ProductItems WHERE ProductItemId = @piid";
                            int stock;
                            using (var cmd = new SqlCommand(checkQty, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@piid", item.ProductItemId);
                                stock = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            if (item.Quantity > stock)
                                throw new InvalidOperationException($"Недостаточно остатка для позиции «{item.ProductName}» ({item.SizeValue}). Доступно: {stock}.");

                            const string insertItem = @"
                                INSERT INTO OrderItems (OrderId, ProductItemId, Quantity, UnitPrice)
                                VALUES (@oid, @piid, @qty, @price)";
                            using (var cmd = new SqlCommand(insertItem, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@oid", orderId);
                                cmd.Parameters.AddWithValue("@piid", item.ProductItemId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.UnitPrice);
                                cmd.ExecuteNonQuery();
                            }

                            const string updateStock = "UPDATE ProductItems SET Quantity = Quantity - @qty WHERE ProductItemId = @piid";
                            using (var cmd = new SqlCommand(updateStock, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@piid", item.ProductItemId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Order> GetOrders()
        {
            var list = new List<Order>();
            const string query = @"
                SELECT o.OrderId, o.OrderNumber, o.OrderDate, o.ClientId,
                       (c.LastName + N' ' + c.FirstName + ISNULL(N' ' + c.MiddleName, N'')) AS ClientName,
                       ISNULL(SUM(oi.Quantity * oi.UnitPrice), 0) AS TotalSum
                FROM Orders o
                JOIN Clients c ON c.ClientId = o.ClientId
                LEFT JOIN OrderItems oi ON oi.OrderId = o.OrderId
                GROUP BY o.OrderId, o.OrderNumber, o.OrderDate, o.ClientId, c.LastName, c.FirstName, c.MiddleName
                ORDER BY o.OrderDate DESC, o.OrderId DESC";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Order
                        {
                            OrderId = Convert.ToInt32(reader["OrderId"]),
                            OrderNumber = reader["OrderNumber"].ToString(),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            ClientId = Convert.ToInt32(reader["ClientId"]),
                            ClientName = reader["ClientName"].ToString().Trim(),
                            TotalSum = Convert.ToDecimal(reader["TotalSum"])
                        });
                    }
                }
            }
            return list;
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            var list = new List<OrderItem>();
            const string query = @"
                SELECT oi.OrderItemId, oi.OrderId, oi.ProductItemId, p.ProductName, p.Manufacturer,
                       s.SizeValue, oi.Quantity, oi.UnitPrice
                FROM OrderItems oi
                JOIN ProductItems pi ON pi.ProductItemId = oi.ProductItemId
                JOIN Products p ON p.ProductId = pi.ProductId
                JOIN Sizes s ON s.SizeId = pi.SizeId
                WHERE oi.OrderId = @oid";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@oid", orderId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new OrderItem
                        {
                            OrderItemId = Convert.ToInt32(reader["OrderItemId"]),
                            OrderId = Convert.ToInt32(reader["OrderId"]),
                            ProductItemId = Convert.ToInt32(reader["ProductItemId"]),
                            ProductName = reader["ProductName"].ToString(),
                            Manufacturer = reader["Manufacturer"].ToString(),
                            SizeValue = reader["SizeValue"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                        });
                    }
                }
            }
            return list;
        }

        public void DeleteOrder(int orderId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        const string restore = @"
                            UPDATE pi
                            SET pi.Quantity = pi.Quantity + oi.Quantity
                            FROM ProductItems pi
                            JOIN OrderItems oi ON oi.ProductItemId = pi.ProductItemId
                            WHERE oi.OrderId = @oid";
                        using (var cmd = new SqlCommand(restore, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@oid", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        const string deleteItems = "DELETE FROM OrderItems WHERE OrderId = @oid";
                        using (var cmd = new SqlCommand(deleteItems, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@oid", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        const string deleteOrder = "DELETE FROM Orders WHERE OrderId = @oid";
                        using (var cmd = new SqlCommand(deleteOrder, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@oid", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateOrderDate(int orderId, DateTime newDate)
        {
            const string query = "UPDATE Orders SET OrderDate = @dt WHERE OrderId = @oid";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@dt", newDate.Date);
                cmd.Parameters.AddWithValue("@oid", orderId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteOrderItem(int orderItemId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int piid, qty;
                        const string getInfo = "SELECT ProductItemId, Quantity FROM OrderItems WHERE OrderItemId = @id";
                        using (var cmd = new SqlCommand(getInfo, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", orderItemId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read()) return;
                                piid = Convert.ToInt32(r["ProductItemId"]);
                                qty = Convert.ToInt32(r["Quantity"]);
                            }
                        }

                        const string restore = "UPDATE ProductItems SET Quantity = Quantity + @qty WHERE ProductItemId = @piid";
                        using (var cmd = new SqlCommand(restore, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@piid", piid);
                            cmd.ExecuteNonQuery();
                        }

                        const string del = "DELETE FROM OrderItems WHERE OrderItemId = @id";
                        using (var cmd = new SqlCommand(del, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", orderItemId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
