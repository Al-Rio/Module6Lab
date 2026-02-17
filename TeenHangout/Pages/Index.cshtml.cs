using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace TeenHangout.Pages;
public class IndexModel : PageModel
{
    //Attributes of the index model class - they store 
    // characteristics of the class
    public User[] Users { get; set; }
    public Post[] Posts { get; set; }
    // This is the method that is called automatically when the page
    //loads the first time - because that is an HTTP get request
    public void OnGet()
    {
        //Create array of users
        Users = new User[] {
            new User("MusicLover", 15, "Purple"),
            new User("GamerGirl", 16, "Red"),
            new User("BookWorm", 15, "Yellow")
        }; //end array
        //Create an array of posts
        Posts = new Post[] {
            new Post("GamerGirl", "Anyone want to play online later?", 30),
            new Post("BookwormBen", "reading the best book ever!", 15),
            new Post("MusicLover", "Concert next week! So excited.", 22)
        };
    }
}