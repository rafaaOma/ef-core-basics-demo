using Microsoft.EntityFrameworkCore;
public class StudentEfDemo
{
    public static void Run()//CURD operations
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated();

        if (!context.Students.Any())
        {
            context.Students.Add(new Student
            {
                Name = "Rafaa",
                Age = 22
            });
            context.SaveChanges();
        }

        var tracked = context.Students.First();
        Console.WriteLine($"Before: {context.Entry(tracked).State}");//track state of first entity

        tracked.Age++;//didn't applyed changes in database yet
        Console.WriteLine($"After change: {context.Entry(tracked).State}");

        context.SaveChanges();
        Console.WriteLine($"After save: {context.Entry(tracked).State}");

        var detached = context.Students
            .AsNoTracking()
            .First(); //fetch entity without tracking its state

        Console.WriteLine($"AsNoTracking state: {context.Entry(detached).State}");

       
//fetch data from database
var students = context.Students.ToList();
foreach (var s in students)
{
    Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
}
//count
var count = context.Students.Count();
Console.WriteLine($"Students count = {count}");
 /*
//update
var stu = context.Students.First(s => s.Id == 1);
stu.Age = 23;
context.SaveChanges();
//delete
// var student = context.Students.First(s => s.Id == 1);
// context.Students.Remove(student);
// context.SaveChanges();*/
    }
}