using System;
using System.Collections.Generic;

namespace EventManagement.Api.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // 1 user -> many registrations
        public List<Registration> Registrations { get; set; } = new();
    }
}