namespace DI_Service_Lifetime.Services
{
    public class TransientGuidServices : ITransientGuidServices
    {
        private readonly Guid ID;
        public TransientGuidServices()
        {
            ID = Guid.NewGuid();
        }
        public string GetGuid()
        {
            return ID.ToString();
        }
    }
}
