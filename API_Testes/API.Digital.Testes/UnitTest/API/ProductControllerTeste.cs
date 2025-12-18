
using API.Digital.Domain.Entities;
using API.Digital.Infrastructure.Repositories;
using API.Digital.Testes.Fixtures;
using Xunit;


namespace API.Digital.Testes.UnitTest.API
{
    public class ProductControllerTeste : IClassFixture<DataBaseFixture>
    {
        public DataBaseFixture Fixure { get; set; }

        public ProductControllerTeste(DataBaseFixture fixture) 
        { 
            Fixure = fixture;
        }

        [Fact]
        public void GetProduct_returnProduct()
        { 
            //Arrange
            using var context = Fixure.CreateContext();
            var controller = new ProductRepository(context);
            var idProduct = 3;
            var nameProduct = "Shampoo";

            //Act

            var result = controller.GetProductByIdAsync(idProduct).Result;

            //Assert
            Assert.Equal(nameProduct, result.Name);

        }

        [Fact]
        public void AddProduct()
        {
            //Arrange
            using var context = Fixure.CreateContext();
            context.Database.BeginTransaction();

            var controller = new ProductRepository(context);

            var product = new Product
            {

                Name = "Produto Teste",
                Description = "Descrição Produto Teste",
                Price = 1,
                StockQuantity = 1,

            };

            //Act

            var result = controller.CreateProductAsync(product).Result;
            context.ChangeTracker.Clear();

            //Assert
            var productResult = context.Product.Single(b => b.Name == "Produto Teste");
            Assert.Equal(1, productResult?.Price);

        }

        [Fact]
        public void DeleteProduct()
        {
            //Arrange
            using var context = Fixure.CreateContext();
            context.Database.BeginTransaction();

            var controller = new ProductRepository(context);

            var product = 3;


            //Act

            var result = controller.DeleteProductAsync(product);
            bool productResult = false;
            if (controller.GetProductByIdAsync(product).Result == null)
            { productResult = true; }

            //Assert
            Assert.False(productResult);
            context.ChangeTracker.Clear();
        }

        [Fact]
        public void UpdateProduct()
        {
            //Arrange
            using var context = Fixure.CreateContext();
            context.Database.BeginTransaction();

            var controller = new ProductRepository(context);
            int productId = 3;
            var product = new Product
            {

                Name = "Produto Teste",
                Description = "Descrição Produto Teste",
                Price = 1,
                StockQuantity = 1,
             };


            //Act

            var result = controller.UpdateProductAsync(productId,product).Result;
            context.ChangeTracker.Clear();

            //Assert
            var productResult = context.Product.Single(b => b.Id == 3);
            Assert.Equal(1, productResult?.Price);
            Assert.Equal("Produto Teste", productResult?.Name);

        }

    }
}
