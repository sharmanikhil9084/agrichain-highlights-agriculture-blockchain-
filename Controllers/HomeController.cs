using Dapper;
using OrganicFoodSupply.Interfaces;
using OrganicFoodSupply.Models;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Text;
using Nethereum.Web3;
using Nethereum.Hex.HexTypes;
using Nethereum.Web3.Accounts;
using Nethereum.RPC.Eth.DTOs;
using Nethereum.Util;
using static Dapper.SqlMapper;
using Nethereum.Contracts;
using System.Threading;

namespace OrganicFoodSupply.Controllers
{
    public class HomeController : Controller
    {
    
        public static string nodeUrl = "http://127.0.0.1:7545"; // Ganache RPC URL
        public static string privateKey = "b0f65d0c091a17e4c3eac81eed3febda62b4edc3744b2959606b5fa7062d9722";
        public static string contractAddress = "0xBFa944C4C7977423B7FaF3a2C1589C6B870Cf1Cb";
        public static string abi = "[\r\n\t{\r\n\t\t\"inputs\": [\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_productId\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_productName\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_productCategory\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_productDesc\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_harvestingDate\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_status\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t}\r\n\t\t],\r\n\t\t\"name\": \"addProduct\",\r\n\t\t\"outputs\": [],\r\n\t\t\"stateMutability\": \"nonpayable\",\r\n\t\t\"type\": \"function\"\r\n\t},\r\n\t{\r\n\t\t\"anonymous\": false,\r\n\t\t\"inputs\": [\r\n\t\t\t{\r\n\t\t\t\t\"indexed\": false,\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"productId\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"indexed\": false,\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"productName\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"indexed\": false,\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"status\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t}\r\n\t\t],\r\n\t\t\"name\": \"ProductAdded\",\r\n\t\t\"type\": \"event\"\r\n\t},\r\n\t{\r\n\t\t\"anonymous\": false,\r\n\t\t\"inputs\": [\r\n\t\t\t{\r\n\t\t\t\t\"indexed\": false,\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"productId\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"indexed\": false,\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"newStatus\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t}\r\n\t\t],\r\n\t\t\"name\": \"StatusUpdated\",\r\n\t\t\"type\": \"event\"\r\n\t},\r\n\t{\r\n\t\t\"inputs\": [\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_productId\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_newStatus\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t}\r\n\t\t],\r\n\t\t\"name\": \"updateStatus\",\r\n\t\t\"outputs\": [],\r\n\t\t\"stateMutability\": \"nonpayable\",\r\n\t\t\"type\": \"function\"\r\n\t},\r\n\t{\r\n\t\t\"inputs\": [\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"_productId\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t}\r\n\t\t],\r\n\t\t\"name\": \"getProduct\",\r\n\t\t\"outputs\": [\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t},\r\n\t\t\t{\r\n\t\t\t\t\"internalType\": \"string\",\r\n\t\t\t\t\"name\": \"\",\r\n\t\t\t\t\"type\": \"string\"\r\n\t\t\t}\r\n\t\t],\r\n\t\t\"stateMutability\": \"view\",\r\n\t\t\"type\": \"function\"\r\n\t}\r\n]";

        private readonly string _configuration;
        private readonly IDapper _Idapper;
        public HomeController(IConfiguration configuration, IDapper idapper)
        {
            _configuration = configuration.GetConnectionString("DefaultConnection");
            _Idapper = idapper;
        }

        protected bool IsUserLoggedIn()
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        protected bool IsAdmin()
        {
            try
            {
                var roleName = HttpContext.Session.GetString("RoleName");
                if (roleName == "Admin")
                {
                    return true;
                }
                return false;
            }
            catch (Exception )
            {

                return false;
            }
        }
        protected bool IsFarmer()
        {
            try
            {
                var roleName = HttpContext.Session.GetString("RoleName");
                if (roleName == "Farmer")
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {

                return false;
            }
        }
        protected bool IsDistributor()
        {
            try
            {
                var roleName = HttpContext.Session.GetString("RoleName");
                if (roleName == "Distributor")
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {

                return false;
            }
        }
        protected bool IsRetailer()
        {
            try
            {
                var roleName = HttpContext.Session.GetString("RoleName");
                if (roleName == "Retailer")
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {

                return false;
            }
        }
        protected bool IsConsumer()
        {
            try
            {
                var roleName = HttpContext.Session.GetString("RoleName");
                if (roleName == "Consumer")
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {

                return false;
            }
        }



        [Route("add-product")]
        public async Task<IActionResult> AddProduct()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            if (!IsFarmer())
            {
                return RedirectToAction("Login", "Home");
            }
            
            CustomModels customModels = new CustomModels();
            try
            {
                List<OrganicProductCategories> organicProductCategories = new List<OrganicProductCategories>();
                List<UserListToSend> distributorList = new List<UserListToSend>();

                organicProductCategories = await _Idapper.GetAll<OrganicProductCategories>("usp_GetOrganicProductCategories", null, System.Data.CommandType.StoredProcedure);
                distributorList = await _Idapper.GetAll<UserListToSend>("usp_GetDistributorList", null, System.Data.CommandType.StoredProcedure);
                
                customModels.DistributorLists = distributorList;
                customModels.OrganicProductCategories = organicProductCategories;

            }
            catch (Exception ex)
            {

            }
            return View(customModels);
        }
        [Route("admin-product")]
        public async Task<IActionResult> AdminProduct()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }
            try
            {

            }
            catch (Exception ex)
            {

            }
            return View();
        }
        [Route("distributor-product")]
        public async Task<IActionResult> DistributorProduct()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            if (!IsDistributor())
            {
                return RedirectToAction("Login", "Home");
            }
            
            CustomModels customModels = new CustomModels();
            try
            {
                List<UserListToSend> distributorList = new List<UserListToSend>();

                distributorList = await _Idapper.GetAll<UserListToSend>("usp_GetRetailerList", null, System.Data.CommandType.StoredProcedure);

                customModels.RetailerLists = distributorList;

            }
            catch (Exception ex)
            {

            }
            return View(customModels);
        }
        [Route("retailer-product")]
        public async Task<IActionResult> RetailerProduct()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            if (!IsRetailer())
            {
                return RedirectToAction("Login", "Home");
            }
            CustomModels customModels = new CustomModels();
            try
            {
                List<UserListToSend> consumerLists = new List<UserListToSend>();

                consumerLists = await _Idapper.GetAll<UserListToSend>("usp_GetConsumerList", null, System.Data.CommandType.StoredProcedure);

                customModels.ConsumerLists = consumerLists;

            }
            catch (Exception ex)
            {

            }
            return View(customModels);
        }
        [Route("consumer-product")]
        public async Task<IActionResult> ConsumerProduct()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            if (!IsConsumer())
            {
                return RedirectToAction("Login", "Home");
            }
            try
            {
            }
            catch (Exception ex)
            {
            }
            return View();
        }

       

        [Route("users")]
        public async Task<IActionResult> Users()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Home");
            }

			List<Roles> roles = new List<Roles>();
			roles = await _Idapper.GetAll<Roles>("ups_GetRoles", null, System.Data.CommandType.StoredProcedure);


			return View(roles);
        }

        [Route("GetProductHistory")]
        public async Task<IActionResult> GetProductHistory(string productId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            List<ProductTransaction> productTransaction = new List<ProductTransaction>();
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(productId))
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("ProductId", productId);
                productTransaction = await _Idapper.GetAll<ProductTransaction>("usp_GetProductHistory", dynamicParameters, System.Data.CommandType.StoredProcedure);
                
               

                sb.AppendLine($"<h5 style='text-align: center;background: paleturquoise;'>Product Name: {productTransaction.First().ProductName}</h5>");

                sb.AppendLine("<table class='table table-bordered'>");

                sb.AppendLine("<thead>");
                sb.AppendLine("<tr style='background-color: #4CAF50; color: white;'>");
                sb.AppendLine("<th>User From</th>");
                sb.AppendLine("<th>Status</th>");
                sb.AppendLine("<th>To User</th>");
                sb.AppendLine("<th>Blockchain Transaction ID</th>");
                sb.AppendLine("<th>Transfer Date</th>");
                sb.AppendLine("</tr>");
                sb.AppendLine("</thead>");

                sb.AppendLine("<tbody>");
                foreach (var transaction in productTransaction)
                {
                    sb.AppendLine("<tr>");
                    sb.AppendLine($"<td>{transaction.UserFrom}</td>");
                    sb.AppendLine($"<td>{transaction.Status}</td>");
                    sb.AppendLine($"<td>{transaction.ToUser}</td>");
                    sb.AppendLine($"<td style='word-wrap: break-word; max-width: 250px;'>{transaction.BlockChainTxnId}</td>");
                    sb.AppendLine($"<td>{transaction.TransferDate}</td>");
                    sb.AppendLine("</tr>");
                }
                sb.AppendLine("</tbody>");

                sb.AppendLine("</table>");
            }
            return Json(sb.ToString());
        }



        [Route("ResetPassword")]
        public async Task<IActionResult> ResetPassword(string userId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;
            try
            {
                DeviceList device = new DeviceList();

                List<SqlParameter> sqlParameters = new List<SqlParameter>()
                {
                new SqlParameter("UserId",userId),
                 new SqlParameter("Password",EncodePasswordToBase64("12345")),
                };

                DataTable dt = await ExecuteCommandAsync(_configuration, "usp_ResetPassword", sqlParameters);
                message = "Password reset successfully";
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(message);
        }
        [Route("EnableDisableUser")]
        public async Task<IActionResult> EnableDisableUser(string userId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;
            try
            {
                DeviceList device = new DeviceList();

                List<SqlParameter> sqlParameters = new List<SqlParameter>()
                {
                new SqlParameter("UserId",userId)
                };

                DataTable dt = await ExecuteCommandAsync(_configuration, "usp_EnableDisable", sqlParameters);
                message = "Status changed successfully";
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(message);
        }


        [Route("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            var userList = new List<UserList>();
            try
            {
                string userId = HttpContext.Session.GetString("UserId");
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("UserId", userId);
                userList = await _Idapper.GetAll<UserList>("usp_GetUserList", dynamicParameters, System.Data.CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {

            }
            return Json(userList);
        }
        [Route("GetProductsForAdmin")]
        public async Task<IActionResult> GetProductsForAdmin()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            var productList = new List<ProductList>();
            try
            {
                productList = await _Idapper.GetAll<ProductList>("usp_GetProductsForAdmin", null, System.Data.CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {

            }
            return Json(productList);
        }
        [Route("GetProductsForFarmer")]
        public async Task<IActionResult> GetProductsForFarmer()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            var productList = new List<ProductList>();
            try
            {
                string userId = HttpContext.Session.GetString("UserId");
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("FarmerId", userId);
                productList = await _Idapper.GetAll<ProductList>("usp_GetProductsForFarmer", dynamicParameters, System.Data.CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {

            }
            return Json(productList);
        }
        [Route("GetProductsForDistributors")]
        public async Task<IActionResult> GetProductsForDistributors()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            var productList = new List<ProductList>();
            try
            {
                string userId = HttpContext.Session.GetString("UserId");
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("DistributorId", userId);
                productList = await _Idapper.GetAll<ProductList>("usp_GetProductsForDistributor", dynamicParameters, System.Data.CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {

            }
            return Json(productList);
        }
        [Route("GetProductsForRetailer")]
        public async Task<IActionResult> GetProductsForRetailer()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            var productList = new List<ProductList>();
            try
            {
                string userId = HttpContext.Session.GetString("UserId");
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("RetailerId", userId);
                productList = await _Idapper.GetAll<ProductList>("usp_GetProductsForRetailer", dynamicParameters, System.Data.CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {

            }
            return Json(productList);
        }
        [Route("GetProductsForConsumer")]
        public async Task<IActionResult> GetProductsForConsumer()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            var productList = new List<ProductList>();
            try
            {
                string userId = HttpContext.Session.GetString("UserId");
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("ConsumerId", userId);
                productList = await _Idapper.GetAll<ProductList>("usp_GetProductsForConsumer", dynamicParameters, System.Data.CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {

            }
            return Json(productList);
        }

        [Route("AddUser")]
        public async Task<IActionResult> AddUser(string loginId, string password, string mobile, string name, string role)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;
            try
            {
                string userId = HttpContext.Session.GetString("UserId");
                List<SqlParameter> sqlParameters = new List<SqlParameter>()
                {
                    new SqlParameter("LoginId", loginId),
                    new SqlParameter("Name", name),
                    new SqlParameter("Role", role),
                    new SqlParameter("Password", EncodePasswordToBase64(password)),
                    new SqlParameter("Mobile", mobile),
                    new SqlParameter("Createdby", userId)
                };

                DataTable dt = await ExecuteCommandAsync(_configuration, "usp_AddUser", sqlParameters);
                if (dt.Rows.Count > 0)
                {
                    message = dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(message);
        }
        [Route("SendProductToDistributor")]
        public async Task<IActionResult> SendProductToDistributor(string distributorId, string productId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(productId) && !string.IsNullOrEmpty(distributorId))
                {
                    
                    string userId = HttpContext.Session.GetString("UserId");
                    List<SqlParameter> sqlParameters = new List<SqlParameter>()
                    {
                    new SqlParameter("DistributorId", distributorId),
                    new SqlParameter("ProductId", productId),
                    new SqlParameter("UpdatedBy", userId),
                    };

                    var account = new Account(privateKey);
                    var web3 = new Web3(account, nodeUrl);
                    var contract = web3.Eth.GetContract(abi, contractAddress);

                    DataTable dt = await ExecuteCommandAsync(_configuration, "usp_ProductSendToDistributor", sqlParameters);
                    if (dt.Rows.Count > 0)
                    {
                        message = dt.Rows[0][0].ToString();
                        return Json(message);
                    }
                    var trans = await UpdateStatusAsync(account,contract,productId, "Being Transported");

                    if (trans != null)
                    {
                        List<SqlParameter> Parameters = new List<SqlParameter>()
                        {
                            new SqlParameter("ProductId", productId),
                            new SqlParameter("BlockchainTxnId", trans),
                        };

                        dt = await ExecuteCommandAsync(_configuration, "usp_UpdateTransactionHashToDistributor", Parameters);
                    }
                  

                }
                

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(message);
        }
        public static async Task<string> UpdateStatusAsync(Account account,Contract contract,string productId, string status)
        {
            

            var updateStatusFunction = contract.GetFunction("updateStatus");
            var transactionHash = await updateStatusFunction.SendTransactionAsync(account.Address,
                new Nethereum.Hex.HexTypes.HexBigInteger(3000000), null, productId, status);

            return transactionHash;
        }

        [Route("SendProductToRetailer")]
        public async Task<IActionResult> SendProductToRetailer(string retailer, string productId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;
            try
            {
                if(!string.IsNullOrEmpty(retailer) && !string.IsNullOrEmpty(productId))
                {
                    string userId = HttpContext.Session.GetString("UserId");
                    List<SqlParameter> sqlParameters = new List<SqlParameter>()
                    {
                    new SqlParameter("RetailerId", retailer),
                    new SqlParameter("ProductId", productId),
                    new SqlParameter("UpdatedBy", userId),
                    };


                    var account = new Account(privateKey);
                    var web3 = new Web3(account, nodeUrl);
                    var contract = web3.Eth.GetContract(abi, contractAddress);

                    DataTable dt = await ExecuteCommandAsync(_configuration, "usp_ProductSendToRetailer", sqlParameters);

                    var trans = await UpdateStatusAsync(account, contract, productId, "Arrived at Retailer");

                    if (trans != null)
                    {
                        List<SqlParameter> Parameters = new List<SqlParameter>()
                        {
                            new SqlParameter("ProductId", productId),
                            new SqlParameter("BlockchainTxnId", trans),
                        };

                        dt = await ExecuteCommandAsync(_configuration, "usp_UpdateTransactionHashToRetailer", Parameters);
                    }
                }
                
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(message);
        }
        [Route("SellToConsumer")]
        public async Task<IActionResult> SellToConsumer(string consumer, string productId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;
            try
            {
                if(!string.IsNullOrEmpty(consumer) && !string.IsNullOrEmpty(productId))
                {
                    string userId = HttpContext.Session.GetString("UserId");
                    List<SqlParameter> sqlParameters = new List<SqlParameter>()
                    {
                    new SqlParameter("ConsumerId", consumer),
                    new SqlParameter("ProductId", productId),
                    new SqlParameter("UpdatedBy", userId),
                    };


                    var account = new Account(privateKey);
                    var web3 = new Web3(account, nodeUrl);
                    var contract = web3.Eth.GetContract(abi, contractAddress);


                    DataTable dt = await ExecuteCommandAsync(_configuration, "usp_ProductSellToConumser", sqlParameters);

                    var trans = await UpdateStatusAsync(account, contract,  productId, "Purchased by Customer");

                    if (trans != null)
                    {
                        List<SqlParameter> Parameters = new List<SqlParameter>()
                        {
                            new SqlParameter("ProductId", productId),
                            new SqlParameter("BlockchainTxnId", trans),
                        };
                        dt = await ExecuteCommandAsync(_configuration, "usp_UpdateTransactionHashToConsumer", Parameters);
                    }
                }
                
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(message);
        }
        [Route("UpdateProfileDetails")]
        public async Task<IActionResult> UpdateProfileDetails(string password, string mobile)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;
            try
            {
                string userId = HttpContext.Session.GetString("UserId");
                List<SqlParameter> sqlParameters = new List<SqlParameter>()
                {
                    new SqlParameter("Password", EncodePasswordToBase64(password)),
                    new SqlParameter("Mobile", mobile),
                    new SqlParameter("UserId", userId)
                };

                DataTable dt = await ExecuteCommandAsync(_configuration, "usp_UpdateProfileDetails", sqlParameters);
                if (dt.Rows.Count > 0)
                {
                    message = dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;

            }
            return Json(message);
        }


  
        [Route("AddProductDetails")]
        public async Task<IActionResult> AddProductDetails(IFormCollection form)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            string message = string.Empty;

            try
            {
                string userId = HttpContext.Session.GetString("UserId");

                string productName = form["productName"];
                string productCategory = form["productCategory"];
                string productDesc = form["productDesc"];
                string harvestingDate = form["harvestingDate"];

                
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductName", productName));
                sqlParameters.Add(new SqlParameter("ProductCategory", productCategory));
                sqlParameters.Add(new SqlParameter("ProductDesc", productDesc));
                sqlParameters.Add(new SqlParameter("HarvestingDate", harvestingDate));
                sqlParameters.Add(new SqlParameter("FarmerId", userId));

                var account = new Account(privateKey);
                var web3 = new Web3(account, nodeUrl);
                var contract = web3.Eth.GetContract(abi, contractAddress);

                DataTable dt = await ExecuteCommandAsync(_configuration, "usp_AddProductDetails", sqlParameters);
                if (dt.Rows.Count > 0)
                {
                    ProductDetails productDetails = new ProductDetails();
                    productDetails = ConvertDatatableToObject<ProductDetails>(dt);

                   

                    var transactionHash = await AddProductAsync(contract, account, productDetails.ProductId.ToString(), productDetails.Name, productDetails.CategoryId.ToString(), productDetails.Description, productDetails.HarvestDate, "Harvest Completed");
                    if (transactionHash != null)
                    {
                        List<SqlParameter> param = new List<SqlParameter>();
                        param.Add(new SqlParameter("BlockchainTxnId", transactionHash));
                        param.Add(new SqlParameter("ProductId", productDetails.ProductId.ToString()));
                        dt = await ExecuteCommandAsync(_configuration, "usp_UpdateTransacationHash", param);
                    }
                }
              
            }
            catch (Exception ex)
            {
              
                message = ex.Message;

            }
            return Json(message);
        }
        public static async Task<string> AddProductAsync(Contract contract,Account account,string productId, string name,string category, string description, string harvestingDate,string status)
        {
            var addProductFunction = contract.GetFunction("addProduct");
            var transactionHash = await addProductFunction.SendTransactionAsync(account.Address,
            new Nethereum.Hex.HexTypes.HexBigInteger(3000000), null, productId, name, category, description, harvestingDate, status);

            return transactionHash;
        }


        [Route("GetQrCodeDetails")]
        public async Task<IActionResult> GetQrCodeDetails(string productId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            StringBuilder sb = new StringBuilder();
            QrDetails qrDetails = new QrDetails();
            try
            {
                List<ProductTransaction> productTransaction = new List<ProductTransaction>();

                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("ProductId", productId);
                productTransaction = await _Idapper.GetAll<ProductTransaction>("usp_GetProductHistory", dynamicParameters, System.Data.CommandType.StoredProcedure);


                
                sb.Append($"{productTransaction.First().ProductName},Harvested By {productTransaction[0].UserFrom} on {productTransaction[0].TransferDate} and Blockchain TransactionId is {productTransaction[0].BlockChainTxnId}");
                

            }
            catch (Exception ex)
            {
            }
            return Json(sb.ToString());
        }

        [Route("GetProductCertificateDetails")]
        public async Task<IActionResult> GetProductCertificateDetails(string productId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            StringBuilder sb = new StringBuilder();
            try
            {
                List<ProductTransaction> productTransaction = new List<ProductTransaction>();
                if (!string.IsNullOrEmpty(productId))
                {
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    dynamicParameters.Add("ProductId", productId);
                    productTransaction = await _Idapper.GetAll<ProductTransaction>("usp_GetProductHistory", dynamicParameters, System.Data.CommandType.StoredProcedure);

                    if (productTransaction != null)
                    {

                        sb.AppendLine("<div><img style = 'height:150px;width:150px' class='qrcode'></div>");
                        sb.AppendLine($"<h5 style='text-align: center;background: paleturquoise;'>Product Name: {productTransaction.First().ProductName}</h5>");

                        sb.AppendLine("<table class='table table-bordered'>");

                        sb.AppendLine("<thead>");
                        sb.AppendLine("<tr style='background-color: #4CAF50; color: white;'>");
                        sb.AppendLine("<th>User From</th>");
                        sb.AppendLine("<th>Status</th>");
                        sb.AppendLine("<th>To User</th>");
                        sb.AppendLine("<th>Blockchain Transaction ID</th>");
                        sb.AppendLine("<th>Transfer Date</th>");
                        sb.AppendLine("</tr>");
                        sb.AppendLine("</thead>");

                        sb.AppendLine("<tbody>");
                        foreach (var transaction in productTransaction)
                        {
                            sb.AppendLine("<tr>");
                            sb.AppendLine($"<td>{transaction.UserFrom}</td>");
                            sb.AppendLine($"<td>{transaction.Status}</td>");
                            sb.AppendLine($"<td>{transaction.ToUser}</td>");
                            sb.AppendLine($"<td style='word-wrap: break-word; max-width: 250px;'>{transaction.BlockChainTxnId}</td>");
                            sb.AppendLine($"<td>{transaction.TransferDate}</td>");
                            sb.AppendLine("</tr>");
                        }
                        sb.AppendLine("</tbody>");

                        sb.AppendLine("</table>");
                        sb.AppendLine("<style>");
                        sb.AppendLine("thead{color: white;background: #4CAF50; }");
                        sb.AppendLine("</style>");

                    }
                }
            }
            
           
            catch (Exception ex)
            {

            }
            return Json(sb.ToString());
        }

        [Route("")]
        public  async Task<IActionResult> Login()
        {
            List<Roles> roles=new List<Roles>();
            roles = await _Idapper.GetAll<Roles>("ups_GetRoles", null, System.Data.CommandType.StoredProcedure);
            HttpContext.Session.Clear();
            return View(roles);
        }

      
        [Route("profile")]
        public IActionResult Profile()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }
       

        [Route("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Home");
        }
        [Route("CheckUserLogin")]
        public async Task<IActionResult> CheckUserLogin(string userId, string password,string roleId)
        {
            string response = string.Empty;
            try
            {
                LoginDetails loginDetails = new LoginDetails();

                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("UserId", userId);
                dynamicParameters.Add("Password", EncodePasswordToBase64(password));
                dynamicParameters.Add("RoleId", roleId);

                loginDetails = await _Idapper.Get<LoginDetails>("usp_CheckLoginCredentials", dynamicParameters, System.Data.CommandType.StoredProcedure);

                if (loginDetails.Message == null)
                {

                    HttpContext.Session.SetString("UserId", loginDetails.UserId.ToString());
                    HttpContext.Session.SetString("LoginId", loginDetails.LoginId);
                    HttpContext.Session.SetString("Name", loginDetails.Name);
                    HttpContext.Session.SetString("Password", DecodeFrom64(loginDetails.PasswordHash.ToString()));
                    HttpContext.Session.SetString("RoleName", loginDetails.RoleName.ToString());
                    HttpContext.Session.SetString("Mobile", loginDetails.Mobile.ToString());

                    response = "true," + loginDetails.RoleName + "";
                }
                else
                {
                    response = "false,'" + loginDetails.Message + "'";
                }

            }
            catch (Exception ex)
            {
                response = ex.Message;
            }
            return Json(response);
        }



        public async Task<DataTable> ExecuteCommandAsync(string connectionName, string storedProcName, List<SqlParameter>? procParameters = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = new SqlConnection(connectionName))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = cn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.CommandTimeout = 60;
                    if (procParameters != null)
                    {
                        foreach (var procParameter in procParameters)
                        {
                            cmd.Parameters.Add(procParameter);
                        }
                    }
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    da.Fill(dt);
                }
                await cn.CloseAsync();
            }
            return dt;
        }


        public async Task<DataSet> ExecuteCommandSetAsync(string connectionName, string storedProcName, List<SqlParameter>? procParameters = null)
        {
            DataSet ds = new DataSet();

            using (SqlConnection cn = new SqlConnection(connectionName))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = cn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.CommandTimeout = 60;
                    if (procParameters != null)
                    {
                        foreach (var procParameter in procParameters)
                        {
                            cmd.Parameters.Add(procParameter);
                        }
                    }
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    da.Fill(ds);
                }
                await cn.CloseAsync();
            }
            return ds;
        }



        public static string EncodePasswordToBase64(string password)
        {
            try
            {
                byte[] encData_byte = new byte[password.Length];
                encData_byte = System.Text.Encoding.UTF8.GetBytes(password);
                string encodedData = Convert.ToBase64String(encData_byte);
                return encodedData;
            }
            catch (Exception ex)
            {
                throw new Exception("Error in base64Encode" + ex.Message);
            }
        }
        public static string DecodeFrom64(string encodedData)
        {
            System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
            System.Text.Decoder utf8Decode = encoder.GetDecoder();
            byte[] todecode_byte = Convert.FromBase64String(encodedData);
            int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
            char[] decoded_char = new char[charCount];
            utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
            string result = new String(decoded_char);
            return result;
        }

        public static T ConvertDatatableToObject<T>(DataTable dt)
        {
            var columnNames = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName.ToLower()).ToList();
            var properties = typeof(T).GetProperties();

            DataRow row = dt.Rows[0];
            var objT = Activator.CreateInstance<T>();
            foreach (var pro in properties)
            {
                if (columnNames.Contains(pro.Name.ToLower()))
                {
                    try
                    {
                        if (row[pro.Name] == DBNull.Value)
                        {
                            if (pro.PropertyType == typeof(string))
                            {
                                pro.SetValue(objT, string.Empty);
                            }
                            else
                            {
                                pro.SetValue(objT, default);
                            }
                        }
                        else
                        {
                            pro.SetValue(objT, row[pro.Name]);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return objT;
        }

    }

  
}
