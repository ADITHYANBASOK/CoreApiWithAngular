namespace CoreApiWithAngular.Model
{
    public class UserCls
    {
        public int UserId {  get; set; }
        public String? Name { get; set; }
        public int Age { get; set; }
        public String? Address { get; set; }
        public String? Email { get; set; }
        public String? Photo { get; set; }
        public String? Username { get; set; }
        public String? Password { get; set; }


    }

    public class UserCreateDTO
    {
        public String? Name { get; set; }
        public int Age { get; set; }
        public String? Address { get; set; }
        public String? Email { get; set; }
        public IFormFile? Path { get; set; }
        public String? Username { get; set; }
        public String? Password { get; set; }


    }

    public class UserLoginDTO 
    {
        public string? Username { get; set; }
        public string? Password { get; set; }

    }

}
