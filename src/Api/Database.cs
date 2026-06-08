using Npgsql;

namespace Api;

public sealed record Product(int Id, string Name, decimal Price);

/// <summary>
/// Thin data layer over Npgsql (no ORM, on purpose) so the DB spans that show up in the
/// traces are the real queries, not an abstraction's.
/// </summary>
public static class Database
{
    public static async Task InitializeAsync(NpgsqlDataSource db, CancellationToken ct = default)
    {
        await using var cmd = db.CreateCommand(
            """
            CREATE TABLE IF NOT EXISTS products (
                id    serial PRIMARY KEY,
                name  text    NOT NULL,
                price numeric(10,2) NOT NULL
            );
            CREATE TABLE IF NOT EXISTS orders (
                id         uuid PRIMARY KEY,
                sku        text NOT NULL,
                quantity   int  NOT NULL,
                created_at timestamptz NOT NULL DEFAULT now()
            );
            INSERT INTO products (name, price)
            SELECT * FROM (VALUES
                ('Keyboard', 199.90),
                ('Mouse', 89.90),
                ('Monitor', 1299.00),
                ('Webcam', 249.50),
                ('Headset', 349.00)
            ) AS seed(name, price)
            WHERE NOT EXISTS (SELECT 1 FROM products);
            """);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public static async Task<IReadOnlyList<Product>> GetProductsAsync(NpgsqlDataSource db, CancellationToken ct)
    {
        var products = new List<Product>();
        await using var cmd = db.CreateCommand("SELECT id, name, price FROM products ORDER BY id");
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            products.Add(new Product(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2)));
        }

        return products;
    }

    public static async Task<Guid> CreateOrderAsync(NpgsqlDataSource db, string sku, int quantity, CancellationToken ct)
    {
        var id = Guid.CreateVersion7();
        await using var cmd = db.CreateCommand("INSERT INTO orders (id, sku, quantity) VALUES ($1, $2, $3)");
        cmd.Parameters.AddWithValue(id);
        cmd.Parameters.AddWithValue(sku);
        cmd.Parameters.AddWithValue(quantity);
        await cmd.ExecuteNonQueryAsync(ct);
        return id;
    }
}
