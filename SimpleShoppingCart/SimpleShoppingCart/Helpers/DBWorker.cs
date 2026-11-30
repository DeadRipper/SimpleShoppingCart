using Microsoft.EntityFrameworkCore;
using SimpleShoppingCart.Controllers;
using SimpleShoppingCart.Data;
using SimpleShoppingCart.Helpers.InterfacesHelpers;
using SimpleShoppingCart.Models;
using SimpleShoppingCart.Models.DBModels;

namespace SimpleShoppingCart.Helpers
{
    public class DBWorker(SimpleShoppingCartContext _context, ILogger<DBWorker> _logger) : IDBWorker
    {
        public async Task<DBResultType> SaveDataInDB(RegistrationUserModel registrationUserModel)
        {
            await _context.LoginModel.AddAsync(new LoginModel()
            {
                Login = registrationUserModel.Login,
                Password = PasswordHasher.Hash(registrationUserModel.Password),
                Email = registrationUserModel.Email
            });
            await _context.SaveChangesAsync();

            return 0;
        }

        public async Task<bool> UserExists(string login)
        {
            return await _context.LoginModel.AnyAsync(x => x.Login == login);
        }

        public async Task<bool> ValidateCredentials(string login, string password)
        {
            var user = await _context.LoginModel.FirstOrDefaultAsync(x => x.Login == login);
            if (user == null || !PasswordHasher.Verify(password, user.Password, out var needsRehash))
            {
                _logger.LogWarning("Failed sign-in attempt for login {Login}", login);
                return false;
            }

            if (needsRehash)
            {
                // transparently upgrade a legacy plaintext password to a salted hash
                user.Password = PasswordHasher.Hash(password);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> CheckAdminAuth(string login, string password)
        {
            if (!string.Equals(login, "admin", StringComparison.OrdinalIgnoreCase))
                return false;

            if (!await ValidateCredentials(login, password))
                return false;

            _logger.LogWarning("admin detected");
            return true;
        }

        public async Task<List<LoginModel>> UsersInDb()
        {
            return _context.LoginModel.ToList();
        }

        public async Task<List<BoughtedProductsModel>> BoughtedProductsInDb()
        {
            return _context.BoughtedProductsModel.ToList();
        }

        public async Task<List<ShopItems>> ListOfAvailableProducts()
        {
            var shopItems = await _context.ShopModel.ToListAsync(); // materialize first
            var products = new List<ShopItems>();

            foreach (var item in shopItems)
            {
                var firmBadge = await _context.VendorCompaniesModel
                    .Where(xx => xx.Id == item.Id)
                    .Select(xxx => xxx.CompanyName)
                    .FirstOrDefaultAsync();
                products.Add(new ShopItems()
                {
                    Id = item.Id,
                    FirmBadge = firmBadge,
                    Price = item.Price,
                    ProductSubTitle = item.ProductSubTitle,
                    ProductTitle = item.ProductTitle,
                    ProductWeight = item.ProductWeight
                });
            }
            return products;
        }
    }
}