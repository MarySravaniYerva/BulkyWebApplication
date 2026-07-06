namespace DI_Service_Lifetime.Services
{
    public class ScopedGuidServcie :IScopedGuidServcie
    {
        private readonly Guid ID;
        public ScopedGuidServcie()
        {
            ID = Guid.NewGuid();
        }
        public string GetGuid()
        {
            return ID.ToString();
        }
    }
}
