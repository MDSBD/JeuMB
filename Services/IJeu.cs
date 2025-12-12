using System.ServiceModel;

namespace JeuMB.Services
{
    [ServiceContract]

    public interface IJeu
    {
        [OperationContract]
        string genererSecret();
        [OperationContract]
        string comparer(string prop);

    }
}
