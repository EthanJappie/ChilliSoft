using ChilliSoft.Models;
using System.Text.RegularExpressions;

namespace ChilliSoft.Helpers
{
    public class InputDataProcessor
    {
        public required string UserData { get; set; }
        public required string MenuData { get; set; }

        private List<MenuItem> GetMenuData() 
        {
            var menuItems = MenuData.Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries).ToList();
            var menuItemsModel = new List<MenuItem>();
            for (int i = 0; i < menuItems.Count; i++)
            {
                menuItemsModel.Add(new MenuItem
                {
                    Index = i + 1,
                    Name = Regex.Replace(menuItems[i].Trim(), @"\d+,", "").Trim()
                });
            }
            return menuItemsModel;
        }

        public UsersModel GetUserData() 
        {
            var cleanMenuData = GetMenuData();
            var users = new UsersModel();
            var userEntries = UserData.Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries);
            foreach (var entry in userEntries) 
            {
                var parts = entry.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var userName = parts[0].Trim();
                var menuSelections = entry.Replace(userName, "").Replace(" ","").Trim().ToCharArray();
                var menuList = new List<string>();

                var invalidSelections = menuSelections.Where(c => !Regex.IsMatch(c.ToString(), @"[YNyn]")).Any();
                if (invalidSelections)
                {
                   throw new Exception($"Menu selections for user {userName} are invalid.");
                }


                if (menuSelections.Length > cleanMenuData.Count)
                {
                    throw new Exception($"Menu selection length for user {userName} exceeds available menu items.");
                }

                for (int i = 0; i < cleanMenuData.Count; i++)
                {
                    
                    if (i <= menuSelections.Length)
                    {
                        if (menuSelections[i] == 'Y')
                        {
                            menuList.Add(cleanMenuData[i].Name);
                        }
                    }
                }

                users.Users.Add(new UserDetails
                {
                    UserName = userName,
                    MenuItems = menuList
                });

            }
            return users;
        }
    }
}
