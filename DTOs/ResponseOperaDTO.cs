namespace WebApiOperaSimphony.DTOs
{
    public class ResponseOperaDTO
    {
        public string? resort { get; set; }
        public string? apto { get; set; }
        public ResultOperaDTO? result { get; set; }
    }
    public class ResultOperaDTO
    {
        public string? nome_fantasia { get; set; }
        public string? razao_social { get; set; }
        public string? tipo { get; set; }
        public string? cpfCnpj { get; set; }
        public string? logradouro { get; set; }
        public string? bairro { get; set; }
        public string? numero { get; set; }
        public string? complemento { get; set; }
        public string? nomeMunicipio { get; set; }
        public string? cep { get; set; }
        public string? codigoMunicipio { get; set; }
        public string? uf { get; set; }
        public string? pais { get; set; }
        public string? fone { get; set; }
    }
}
