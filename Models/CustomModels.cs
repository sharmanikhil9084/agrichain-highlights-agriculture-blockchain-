using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Contracts;
using Org.BouncyCastle.Asn1.Mozilla;

namespace OrganicFoodSupply.Models
{
    public class CustomModels
    {

        public List<OrganicProductCategories> OrganicProductCategories { get; set; }
        public List<UserListToSend> DistributorLists { get; set; }
        public List<UserListToSend> RetailerLists { get; set; }
        public List<UserListToSend> ConsumerLists { get; set; }
    }

    public class Roles
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
    public class ProductTransaction
    {
        public string ProductName { get; set; }
        public string UserFrom { get; set; }
        public string Status { get; set; }
        public string ToUser { get; set; }
        public string BlockChainTxnId { get; set; }
        public string TransferDate { get; set; }
    }
    public class QrDetails
    {
        public string QrCodeDetails { get; set; }
        public string FitmentImage1 { get; set; }
        public string FitmentImage2 { get; set; }
        public string FitmentImage3 { get; set; }
        public string FitmentImage4 { get; set; }
    }
    public class UserList
    {
        public int UserId { get; set; }
        public string LoginId { get; set; }
        public decimal Mobile { get; set; }
        public string RoleName { get; set; }
        public bool Status { get; set; }
        public string CreatedDate { get; set; }
    }
    public class ProductDetails
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string HarvestDate { get; set; }
    }
    public class ProductList
    {
        public int StatusId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string HarvestDate { get; set; }
        public string CreatedAt { get; set; }
    }
    public class LoginDetails
    {
        public int UserId { get; set; }
        public string LoginId { get; set; }
        public string Name { get; set; }
        public string PasswordHash { get; set; }
        public string RoleName { get; set; }
        public decimal Mobile { get; set; }
        public string Message { get; set; }
    }
    public class AutoFillDetails
    {
        public string RTODistrictCity { get; set; }
        public string RTOState { get; set; }
        public string VehicleType { get; set; }
        public string ManufacturingCompany { get; set; }
        public string DealerName { get; set; }
        public string DealerAddress { get; set; }
        public int Sim1Id { get; set; }
        public int Sim2Id { get; set; }

    }
    public class DeviceList
    {
        public int DeviceId { get; set; }
        public int IsValidToReset { get; set; }
        public string DeviceImei { get; set; }
        public string VltdNumber { get; set; }
        public string Iccid { get; set; }
        public decimal Esim1 { get; set; }
        public decimal Esim2 { get; set; }
        public string CreatedDate { get; set; }

        public string Status { get; set; }
    }
    public class DeviceListDownloadCertificates
    {
        public int CertificateId { get; set; }
        public string CustomerName { get; set; }
        public string DeviceIMEI { get; set; }
        public string ICCIDNumber { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
    }

    public class ImportDevicesModel
    {
        public IFormFile File { get; set; }
    }
    public class DeviceCertificateDetail
    {
        public string RTOState { get; set; }
        public string RTODistrictCity { get; set; }
        public string InstallationDate { get; set; }
        public string FitmentValidUntil { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }
        public string ChassisNumber { get; set; }
        public string EngineNumber { get; set; }
        public string VehicleManufacturingDate { get; set; }
        public string ManufacturingCompany { get; set; }
        public string RegistrationDate { get; set; }
        public string VehicleModel { get; set; }
        public string LastFitnessDate { get; set; }
        public string OwnerName { get; set; }
        public string OwnerAddress { get; set; }
        public string DealerName { get; set; }
        public string DealerAddress { get; set; }
        public decimal Sim1Number { get; set; }
        public decimal Sim2Number { get; set; }
        public string VLTDModel { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceNumber { get; set; }
        public string DeviceIMEI { get; set; }
        public string VltdNumber { get; set; }
        public string NumberOfSOS { get; set; }
        public decimal ICCIDNumber { get; set; }
        public string FitmentImage1 { get; set; }
        public string FitmentImage2 { get; set; }
        public string FitmentImage3 { get; set; }
        public string FitmentImage4 { get; set; }
    }
    public class OrganicProductCategories
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class UserListToSend
    {
        public int UserId { get; set; }
        public string Name { get; set; }
    }
    


}
