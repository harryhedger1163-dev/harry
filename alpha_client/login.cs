using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace alpha_client
{

    public partial class login : DarkFormFixed
    {

        public login()
        {
            InitializeComponent();

        }

        async Task<(bool success, string api_key)> attemptLogin(string username, string password)
        {
            using HttpClient client = new HttpClient();
            string url = "https://alphaduplication.duckdns.org/login";
            string json = $$"""
                {
                    "username": "{{username}}",
                    "password": "{{password}}"
                }
                """;

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(url, content);

            string result = await response.Content.ReadAsStringAsync();

            Console.WriteLine("Status: " + response.StatusCode);
            Console.WriteLine("Response: " + result);

            if (response.IsSuccessStatusCode)
            {
                JsonDocument jsonResponse = JsonDocument.Parse(result);
                string api_key = jsonResponse.RootElement.GetProperty("api_key").GetString();
                // Store the API key for subsequent requests
                return (true, api_key);
            }
            else
            {
                // Handle failed login
                return (false, "");
            }
            





           
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void submit_Click(object sender, EventArgs e)
        {
            var username = tb_username.Text;
            var loginResult = await attemptLogin(tb_username.Text, tb_password.Text);
            if (!loginResult.success)
            {
                MessageBox.Show("Login failed. Please check your username and password.");
            }
            else
            {
                MessageBox.Show("Login successful!: " + loginResult.api_key);
                appSettings.api_key = loginResult.api_key;
                appSettings.username = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

        }
    }
}

