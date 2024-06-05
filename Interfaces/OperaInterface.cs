using WebApiOperaSimphony.DTOs;
using WorkerOperaCloud.Models;

namespace WebApiOperaSimphony.Interfaces
{
    public interface OperaInterface
    {
        public ResponseDtoWithData<ResponseOperaDTO> GetData(string resort, string uhpm);
    }
}
