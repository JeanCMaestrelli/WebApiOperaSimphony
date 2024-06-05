using Oracle.ManagedDataAccess.Client;
using System.Data;
using WebApiOperaSimphony.DTOs;
using WebApiOperaSimphony.Interfaces;
using WorkerOperaCloud.Context;
using WorkerOperaCloud.Models;
using Dapper;
using System.Collections.Generic;

namespace WebApiOperaSimphony.Repository
{
    public class OperaRepositoty: OperaInterface
    {
        private DapperContext _context;
        public OperaRepositoty(DapperContext context) 
        {
            _context = context;
        }

        public ResponseDtoWithData<ResponseOperaDTO> GetData(string resort, string uhpm)
        {           
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var result = connection.Query<OperaDTO>(getQuery(resort, uhpm));
                    connection.Close();
                    connection.Dispose();

                    return new ResponseDtoWithData<ResponseOperaDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = MountResponseOperaDTO(result.ToList())
                    };
                }
                catch (OracleException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<ResponseOperaDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        private List<ResponseOperaDTO> MountResponseOperaDTO(List<OperaDTO> operaDTO)
        {
            List<ResponseOperaDTO> _ResponseOperaDTO = new List<ResponseOperaDTO>();

            foreach (var item in operaDTO)
            {
                ResultOperaDTO resultOpera = new()
                {
                    nome_fantasia = item.NOME_FANTASIA,
                    razao_social = item.RAZAO_SOCIAL,
                    tipo = item.TIPO_PESSOA,
                    cpfCnpj = item.CPFCNPJ,
                    logradouro = item.LOGRADOURO,
                    bairro = item.BAIRRO,
                    numero = item.NUMERO,
                    complemento = item.COMPLEMENTO,
                    nomeMunicipio = item.CIDADE,
                    cep = item.CEP,
                    codigoMunicipio = item.IBGE,
                    uf = item.UF,
                    pais = item.PAIS,
                    fone = item.TELEFONE
                };

                ResponseOperaDTO responseOpera = new()
                {
                    resort = item.RESORT,
                    apto = item.ROOM,
                    result = resultOpera
                };

                _ResponseOperaDTO.Add(responseOpera);
            }
            return _ResponseOperaDTO;
        }

        private string getQuery(string resort, string uhpm)
        {
            string query = @"SELECT 
                    RESERVATION_NAME.RESORT,
                    RESERVATION_DAILY_ELEMENTS.Room,
                        UPPER(DECODE(name.NAME_TYPE, 'D', name.FIRST || ' ' || name.LAST, (name.COMPANY))) NOME_FANTASIA,
                    UPPER(DECODE(name.NAME_TYPE, 'D', name.FIRST || ' ' || name.LAST, UPPER(name.NAME2))) RAZAO_SOCIAL,
                    DECODE(name.NAME_TYPE, 'D', 'F', 'J') TIPO_PESSOA,
                    DECODE(name.NAME_TYPE,
                        'D',
                        SUBSTR(name.UDFC20, 1, 20),
                        SUBSTR(name.UDFC03, 1, 20)) cpfCnpj,
                            NAME_ADDRESS.ADDRESS1 AS logradouro,
                    NAME_ADDRESS.ADDRESS2 AS bairro,
                    NVL(NAME_ADDRESS.ADDRESS3,'01') AS numero,
                    NAME_ADDRESS.ADDRESS4 AS COMPLEMENTO,
                    NAME_ADDRESS.CITY AS CIDADE,
                    NAME_ADDRESS.ZIP_CODE CEP,
                        (SELECT MAX(PCC.DISTRICT)
                    FROM POSTAL_CODES_CHAIN PCC
                    WHERE NAME_ADDRESS.ZIP_CODE BETWEEN PCC.POSTAL_CODE_FROM AND PCC.POSTAL_CODE_TO
                        AND PCC.COUNTRY_CODE = 'BR'
                        AND NAME_ADDRESS.STATE = PCC.STATE_CODE) AS IBGE,
                        NAME_ADDRESS.STATE AS UF,
                    NAME_ADDRESS.COUNTRY AS PAIS,
                        (SELECT CASE
                                WHEN LENGTH(REGEXP_REPLACE(PHONE_NUMBER, '[^0-9]', '')) < 3 THEN
                                NULL
                                ELSE
                                REGEXP_REPLACE(PHONE_NUMBER, '[^0-9]', '')
                        END
                    FROM NAME_PHONE NP
                    WHERE NVL(NP.PRIMARY_YN(+), 'N') = 'Y'
                        AND PHONE_ROLE = 'PHONE'
                        AND NP.NAME_ID = Name.NAME_ID) TELEFONE
                    FROM RESERVATION_DAILY_ELEMENTS
                    INNER JOIN RESERVATION_DAILY_ELEMENT_NAME
                    ON RESERVATION_DAILY_ELEMENT_NAME.RESORT =
                        RESERVATION_DAILY_ELEMENTS.RESORT
                    AND RESERVATION_DAILY_ELEMENT_NAME.RESV_DAILY_EL_SEQ =
                        RESERVATION_DAILY_ELEMENTS.RESV_DAILY_EL_SEQ
                    INNER JOIN RESERVATION_NAME
                    ON RESERVATION_DAILY_ELEMENT_NAME.RESORT = RESERVATION_NAME.RESORT
                    AND RESERVATION_DAILY_ELEMENT_NAME.RESV_NAME_ID =
                        RESERVATION_NAME.RESV_NAME_ID
                    INNER JOIN TRX_ROUTING_INSTRUCTIONS
                    ON TRX_ROUTING_INSTRUCTIONS.RESORT =
                        RESERVATION_DAILY_ELEMENT_NAME.RESORT
                    AND TRX_ROUTING_INSTRUCTIONS.RESV_NAME_ID =
                        RESERVATION_DAILY_ELEMENT_NAME.RESV_NAME_ID
                    LEFT JOIN NAME
                    ON NAME.NAME_ID = nvl(TRX_ROUTING_INSTRUCTIONS.BILL_TO_NAME_ID,
                                            reservation_name.name_id)
                    left join NAME_ADDRESS
                    on NVL(PRIMARY_YN, 'N') = 'Y'
                    and NAME_ADDRESS.NAME_ID = name.name_id
                    WHERE RESERVATION_DAILY_ELEMENTS.RESV_STATUS = 'CHECKED IN'
                    AND RESERVATION_DAILY_ELEMENTS.RESERVATION_DATE = TRUNC(SYSDATE) ";
            if (resort != "0") 
            {
                query += "AND RESERVATION_DAILY_ELEMENTS.RESORT = '" + resort + "' ";
            }
            if (uhpm != "0")
            {
                query += "AND RESERVATION_DAILY_ELEMENTS.ROOM = '" + uhpm + "'";
            }

            return query;
        }
    }
}
