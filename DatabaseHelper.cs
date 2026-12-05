
using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace GospelLink
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
        @"Data Source=laptop-j57m7fpu\SQLEXPRESS;Initial Catalog=GospelLinkDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
        public static void InitializeDatabase()
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                connection.Open();
            }
        }

        public static bool RegisterUser(
            string fullName,
            string username,
            string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            string passwordHash = Convert.ToBase64String(hash);
            string passwordSalt = Convert.ToBase64String(salt);

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    INSERT INTO Users
                    (FullName, Username, PasswordHash, PasswordSalt)
                    VALUES
                    (@FullName, @Username, @PasswordHash, @PasswordSalt)";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@FullName", SqlDbType.NVarChar, 150
                    ).Value = fullName;

                    command.Parameters.Add(
                        "@Username", SqlDbType.NVarChar, 100
                    ).Value = username;

                    command.Parameters.Add(
                        "@PasswordHash", SqlDbType.NVarChar, 256
                    ).Value = passwordHash;

                    command.Parameters.Add(
                        "@PasswordSalt", SqlDbType.NVarChar, 256
                    ).Value = passwordSalt;

                    command.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public static bool ValidateLogin(
            string username,
            string password)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT PasswordHash, PasswordSalt
                    FROM Users
                    WHERE Username = @Username";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Username", SqlDbType.NVarChar, 100
                    ).Value = username;

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        string storedHash = reader.GetString(0);
                        string storedSalt = reader.GetString(1);

                        byte[] salt =
                            Convert.FromBase64String(storedSalt);

                        byte[] expectedHash =
                            Convert.FromBase64String(storedHash);

                        byte[] enteredHash =
                            Rfc2898DeriveBytes.Pbkdf2(
                                password,
                                salt,
                                100000,
                                HashAlgorithmName.SHA256,
                                32
                            );

                        return CryptographicOperations
                            .FixedTimeEquals(
                                enteredHash,
                                expectedHash
                            );
                    }
                }
            }
        }
    }
}
