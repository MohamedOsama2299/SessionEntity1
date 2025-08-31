using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionEntity1.Entites
{

    ////EF Core Support 4 ways for mapping Classes in Database[Taple,View,function] 
    ////1.By Convention[Defult Behaviour]
    ////2.Data Annotations[set of Attributes for Data Validation]
    //3.Fluent APIs
    ////Entity
    //// POCO - Plain Old CLR Object
    //internal class Employee
    //{
    //    public int ID { get; set; } //Public Numeric Property Named'ID' | EmployeeID-->PK-Identity(1,1)
    //    public string Name { get; set; } //Refrence Type :Required [Not allow Null]-Nvarchar(Max)
    //    public int? Age { get; set; } // Value Type :int[Age] -Optional [Allow Null]
    //    public double Salary { get; set; }  //Value Type :float[Salary] [Required ]
    //    public string? Email{ get; set; }  //navchar(max)-[Optional]
    //    public DateTime DateOfCreation { get; set; } //datetime2[Required]
    //}

    //// 2.Data Annotations
    //[Table("Emp", Schema = "dbo")]
    //class Employee
    //{
    //    [Key]
    //    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    //    public int EmpID { get; set; }
    //    [Required]
    //    [Column("EmpName", TypeName = "varchar")]
    //    [MaxLength(50)]
    //    [StringLength(50, MinimumLength = 10)]
    //    public string? Name { get; set; }
    //    [Range(20, 60)]
    //    public int? Age { get; set; }
    //    [EmailAddress]
    //    public string Email { get; set; }
    //    [Phone]
    //    [DataType(DataType.PhoneNumber)]
    //    public string PhoneNumber { get; set; }
    //    [Column(TypeName = "Money")]
    //    [DataType(DataType.Currency)]
    //    public double Salary { get; set; }

    //    [NotMapped]
    //    public double TotalSalary { get; set; }
    //    public string Password { get; set; }

    //}
    class Employee
    {
        public string EmpId { get; set; }
        public string Name { get; set; }
        public int? Age { get; set; }
        public string Email { get; set; }
        public double Salary { get; set; }
        public DateTime DateOfCreation { get; set; }

    }
}
