using SAMPLEHHTPCALLS.Models;
using SAMPLEHHTPCALLS.Services;

namespace SAMPLEHHTPCALLS
{
    public partial class MainPage : ContentPage
    {
        private readonly ApiService _apiService;

        public MainPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void OnGetClicked(object sender, EventArgs e)
        {
            try
            {
                var posts = await _apiService.GetPostsAsync();
               string json = System.Text.Json.JsonSerializer.Serialize(posts);
                await DisplayAlertAsync("Posts", json, "OK");

            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        private async void OnGetByIdClicked(object sender, EventArgs e)
        {
            try
            {
                var post = await _apiService.GetPostByIdAsync();
                string json = System.Text.Json.JsonSerializer.Serialize(post);
                await DisplayAlertAsync("Post", json, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        private async void OnCreateClicked(object sender, EventArgs e)
        {
            try
            {
                var newPost = new Post
                {
                    Title = "Macro Code Tetsing",
                    Body = "Macro Code",
                    UserId = 1
                };
                var createdPost = await _apiService.CreatePostAsync(newPost);
                string json = System.Text.Json.JsonSerializer.Serialize(createdPost);
                await DisplayAlertAsync("Created Post", json, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }
        public async void OnDeleteClicked(object sender, EventArgs e)
        {
            try
            {
                bool isDeleted = await _apiService.DeletePostAsync(1);
                string message = isDeleted ? "Post deleted successfully." : "Failed to delete post.";
                await DisplayAlertAsync("Delete Post", message, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        public async void OnUpdateClicked(object sender, EventArgs e)
        {
            try
            {
                var updatedPost = new Post
                {
                    Id = 1,
                    Title = "Updated Title Macro Code",
                    Body = "Updated Body Macro Code",
                    UserId = 1
                };
                var resultPost = await _apiService.UpdatePostAsync(1, updatedPost);
                string json = System.Text.Json.JsonSerializer.Serialize(resultPost);
                await DisplayAlertAsync("Updated Post", json, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }
    }
}
