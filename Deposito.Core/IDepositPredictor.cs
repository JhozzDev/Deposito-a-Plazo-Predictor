
namespace Deposito.Core;

public interface IDepositPredictor
{
    float Score(BankClient client);
}