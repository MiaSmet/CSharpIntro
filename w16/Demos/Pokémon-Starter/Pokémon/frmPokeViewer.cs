using System.Text.Json;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace Pokémon
{
    public partial class frmPokeViewer : Form
    {


        public frmPokeViewer()
        {
            InitializeComponent();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();
            if(search == "")
            {
                MessageBox.Show("Enter a Pokemon name or Number");
                return;
            }
            string url = "https://pokeapi.co/api/v2/pokemon/" + search;
            try
            {
                //Retrieve JSON from the API
                HttpClient client = new HttpClient();
                string json = await client.GetStringAsync(url);

                //Parse the json
                JsonDocument document = JsonDocument.Parse(json);
                JsonElement pokemon = document.RootElement;

                //Display Name and ID
                string name = pokemon.GetProperty("name").GetString();
                int id = pokemon.GetProperty("id").GetInt32();

                lblName.Text = $"{name.ToUpper()} (#{id})";

                //Display image
                string imageURL = pokemon.GetProperty("sprites")
                                         .GetProperty("other")
                                         .GetProperty("home")
                                         .GetProperty("front_default")
                                         .GetString();

                picSprite.Load(imageURL);
                picSprite.SizeMode = PictureBoxSizeMode.Zoom;

                //Display types
                lblTypes.Text = "Types: ";

                foreach (JsonElement item in pokemon.GetProperty("types").EnumerateArray())
                {
                    string type = item.GetProperty("type")
                                      .GetProperty("name")
                                      .GetString();

                    lblTypes.Text += type + " ";
                }

                //Display stats
                lblStats.Text = "";
                foreach (JsonElement item in pokemon.GetProperty("stats").EnumerateArray())
                {
                    string stat = item.GetProperty("stat")
                                      .GetProperty("name")
                                      .GetString();

                    int value = item.GetProperty("base_stat").GetInt32();

                    lblStats.Text += $"{stat}: {value}\n";
                }

                //Display abilities
                lblAbilities.Text = "Abilities: \n";
                foreach (JsonElement item in pokemon.GetProperty("abilities").EnumerateArray())
                {
                    string ability = item.GetProperty("ability")
                                      .GetProperty("name")
                                      .GetString();

                    lblAbilities.Text += ability + "\n";
                }

                //Display moves
                lblMoves.Text = "Moves: ";
                foreach (JsonElement item in pokemon.GetProperty("moves").EnumerateArray())
                {
                    string moveName = item.GetProperty("move")
                                      .GetProperty("name")
                                      .GetString();
                    //int moveLevel = item.GetProperty("version_group_details")
                    //                    .GetProperty("level_learned_at")
                    //                    .GetInt32();

                    lbxMoves.Items.Add(moveName);
                }
            }
            catch (Exception)
            {
                
                MessageBox.Show("Unable to find Pokemon.");
            }
        }
    }
}
