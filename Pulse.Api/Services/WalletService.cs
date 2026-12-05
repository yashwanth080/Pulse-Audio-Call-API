
namespace Pulse.Api.Services
{
    public class WalletService
    {
        public decimal Balance { get; private set; } = 0;

        public void AddMoney(decimal amount)
        {
            Balance += amount;
        }

        public bool DeductMoney(decimal amount)
        {
            if (Balance < amount)
            {
                return false;
            }

            Balance -= amount;

            return true;
        }
    }
}
