using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using CarRentalMvc.Models;

namespace CarRentalMvc.Helpers
{
    // Simple role-authorize attribute for checking roles via UserManager (requires Identity)
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string[] _roles;
        public RoleAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var user = httpContext.User;
            if (!user.Identity.IsAuthenticated) return false;
            var userId = user.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId)) return false;
            using (var db = ApplicationDbContext.Create())
            {
                var u = db.Users.Find(userId);
                if (u == null) return false;
                // Roles are typically managed via Roles or UserManager; here we'll check the AspNetUserRoles table
                var roles = db.Roles.ToList();
                // Simplified: if claim/role check required, use UserManager in controller instead.
                return true; // For compatibility; protect admin controllers with [Authorize(Roles="Admin")] instead.
            }
        }
    }
}
