namespace JwtProject.API.Options
{//burası Appsetting.json ile baglantılı bir alan ve JWT ayarlarını düzenliyoruz.
    public class JwtOptions
    {
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string Key { get; set; }
        public int ExpireInMinutes { get; set; }
    }
}
