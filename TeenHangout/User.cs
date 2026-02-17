namespace TeenHangout;

    public class User {
        //Attributes - variables that describe the object
        public string Username { get; set; }
        public int Age { get; set; }
        public string FavoriteColor { get; set; }
        //Cosntructor - a special method that makes a new object using
        // the class as a blueprint to do that
        public User(string username, int age, string favoriteColor) {
            //Set the values of the attributes for the new user
            // we are creating
            Username = username;
            Age = age;
            FavoriteColor = favoriteColor;
        } //end user
    } //end class