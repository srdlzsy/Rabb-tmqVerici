using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace webapı1.services
{
    public class ProductService : IDisposable
    {
        private readonly AppDbContext _dbContext;
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext dbContext, ILogger<ProductService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;

            // RabbitMQ bağlantısını ve kanalını oluştur
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                AutomaticRecoveryEnabled = true
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.QueueDeclare(
           queue: "productQueue",
           durable: true,  // Kuyruk kalıcı mı olacak?
           exclusive: false, // Sadece bu bağlantıya mı ait olacak?
           autoDelete: false, // Kullanılmadığında otomatik silinecek mi?
           arguments: null
       ); ;
        }
        public async Task<List<Product>> GetProductsAsync()
        {
            return await _dbContext.Products.ToListAsync();
        }

        public async Task AddProductAsync(ProductDto dto)
        {
            try
            {
                // Veritabanına ürün ekle
                var product = new Product
                {
                    Name = dto.Name,
                    Price = dto.Price
                };

                _dbContext.Products.Add(product);
                await _dbContext.SaveChangesAsync();

                // DTO'yu RabbitMQ kuyruğuna gönder
                var message = JsonConvert.SerializeObject(dto);
                var body = Encoding.UTF8.GetBytes(message);
                try
                {
                    _channel.BasicPublish(
                        exchange: "",
                        routingKey: "productQueue",
                        basicProperties: null,
                        body: body
                    );
                    _logger.LogInformation("Mesaj başarıyla kuyruğa gönderildi: {Message}", message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Mesaj kuyruğa gönderilemedi.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hata oluştu.");
                throw;
            }
        }

        public void Dispose()
        {
            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();
        }
    }

    public class ProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}