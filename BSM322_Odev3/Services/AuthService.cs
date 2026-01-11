using Firebase.Auth;
using Firebase.Auth.Providers;
using System;
using System.Threading.Tasks;

namespace BSM322_Odev3.Services
{
    public class AuthService
    {
        // Firebase konsolundan aldığım API anahtarları, bunlar olmadan bağlantı çalışmıyor.
        private const string ApiKey = "AIzaSyCe4MiGY60wvdDZFBfuXzzxjtxcfs7Y9CU";
        private const string AuthDomain = "bsm322-odev-a35be.firebaseapp.com";

        private readonly FirebaseAuthClient _authClient;

        public AuthService()
        {
            // Firebase ayarlarını burada yapılandırıyorum.
            // Sadece Email/Şifre ile giriş yöntemini ekledim.
            var config = new FirebaseAuthConfig
            {
                ApiKey = ApiKey,
                AuthDomain = AuthDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };

            _authClient = new FirebaseAuthClient(config);
        }

        // Giriş yapma fonksiyonu. Email ve şifreyi alıp Firebase'e soruyoruz.
        public async Task<string> LoginAsync(string email, string password)
        {
            try
            {
                // Giriş başarılı olursa bize bir kullanıcı bilgisi dönüyor.
                var userCredential = await _authClient.SignInWithEmailAndPasswordAsync(email, password);
                // Token'ı alıp geri döndürüyorum ki girişin başarılı olduğunu anlayalım.
                return await userCredential.User.GetIdTokenAsync();
            }
            catch
            {
                // Eğer şifre yanlışsa veya kullanıcı yoksa null dönsün, hatayı arayüzde basarız.
                return null;
            }
        }

        // Kayıt olma fonksiyonu.
        public async Task<bool> RegisterAsync(string email, string password, string displayName)
        {
            try
            {
                // Yeni kullanıcıyı oluşturuyoruz.
                await _authClient.CreateUserWithEmailAndPasswordAsync(email, password, displayName);
                return true; // Sorun çıkmazsa işlem tamam.
            }
            catch
            {
                return false; // Hata olursa (mesela email zaten varsa) false dönüyoruz.
            }
        }
    }
}