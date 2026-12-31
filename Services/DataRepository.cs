using Assignment4_Smart_UI.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;
using Newtonsoft.Json;

using System.Diagnostics.Metrics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Threading.Tasks;

using User = Assignment4_Smart_UI.Models.User;



namespace Assignment4_Smart_UI.Services
{
    internal class DataRepository
    {
        //CONECT TO FIREBASE DATABASE

        private FirebaseAuthClient authConnectionClient;
        private FirebaseClient fireBaseConnectionClient;

        const string APIKEY = "AIzaSyDQ4DTlidEHnxaDG8SpvzmNKHp2uHQk7Xg";
        const string AUTHDOMAIN = "test-2e60e.firebaseapp.com";
        const string DBDOMAIN = "https://test-2e60e-default-rtdb.europe-west1.firebasedatabase.app";


        public static void InitConnection()
        {
            FirebaseAuthConfig config = new FirebaseAuthConfig()
            {
                ApiKey = APIKEY,
                AuthDomain = AUTHDOMAIN,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                },
                UserRepository = new FileUserRepository("appUserData")
            };

            authConnectionClient = new FirebaseAuthClient(config);

            firec

        }




        //public static List<Ingredient> ingredients = new List<Ingredient>()
        //{
        //    new Ingredient() { Name = "Milk", Amount = 5, Weight = 2.4, Liquid = true , Image = "milk.jpg" },
        //    new Ingredient() { Name = "Egg", Amount = 2, Weight = 1.1, Liquid = false , Image = "eggs.jpg" },
        //    new Ingredient() { Name = "Bread", Amount = 7, Weight = 3.3, Liquid = false , Image = "bread.jpg" }


        //};
        //public static List<Ingredient> GetIngredients()
        //{
        //    return ingredients;
        //}
        //public static List<User> users = new List<User>()
        //{
        //    new User() {  ID = "1", Email = "yair.gueta.09@gmail.com", Password = "sheleg2009", FName = "Gueta", PName = "Yair" },
        //    new User() {  ID = "2", Email = "Mody.Glimfeather@gmail.com", Password = "Rock123", FName = "Glimfeather", PName = "Mody" }
        //};


    }
}