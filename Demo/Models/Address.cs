using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    ///internal class Address
    ///{
    ///    public int EmpId { get; set; } // Employee Primary Key And Foreign Key [Shared PK]
    ///    public string? City { get; set; }
    ///    public string? Street { get; set; }
    ///    public string? Country { get; set; }
    ///
    ///    public Employee Employee { get; set; } = null!;
    ///
    ///}

    // Using Owned Relationship
    [Owned]
    internal class Address
    {
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Country { get; set; }
    }
}
