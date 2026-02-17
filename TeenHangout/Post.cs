namespace TeenHangout;
//Class for creating a new post on the social media site
public class Post {
    //Attributes - variables that describe a post object
    public string Username { get; set; }
    public string Content { get; set; }
    public int Likes { get; set; }
    //constructor method - create a new post object
    public Post(string username, string content, int likes) {
        //Set the values of the attributes to the variables 
        // that are passed in
        Username = username;
        Content = content;
        Likes = likes;
    }//end constructor
}