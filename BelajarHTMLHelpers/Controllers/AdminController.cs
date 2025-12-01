using BelajarHTMLHelpers.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BelajarHTMLHelpers.Controllers
{
    public class AdminController : Controller
    {

        private List<Role> GetAvailableRoles()
        {
            return new List<Role>
            {
                new Role { RoleId = 1, RoleName = "Administrator" },
                new Role { RoleId = 2, RoleName = "Editor" },
                new Role { RoleId = 3, RoleName = "Viewer" },
                new Role { RoleId = 4, RoleName = "Contributor" }
            };
        }

        public IActionResult AssignRoles(int UserId = 1)
        {
            var model = new UserRoleViewModel
            {
                UserId = UserId,
                UserName = "fauzi.apridal",
                AvailableRoles = GetAvailableRoles(),
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult AssignRoles(UserRoleViewModel model)
        {
            model.AvailableRoles = GetAvailableRoles();

            if (model.SelectedRoleIds != null && model.SelectedRoleIds.Any())
            {
                var assignedRoles = model.AvailableRoles
                     .Where(role => model.SelectedRoleIds.Contains(role.RoleId))
                     .ToList();
                ViewBag.Message = $"Roles assigned to {model.UserName}: {string.Join(", ", assignedRoles.Select(r => r.RoleName))}";
            }
            else
            {
                ViewBag.Message = "No role selected";
            }
            return View(model);
        }
    }
}
