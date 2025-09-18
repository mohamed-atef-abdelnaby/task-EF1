using System;
using System.Linq;
using P01_StudentSystem.Models;

namespace P01_StudentSystem.Data
{
    public static class SeedData
    {
        public static void Initialize(StudentSystemContext context)
        {
            if (context.Students.Any() || context.Courses.Any())
                return;

            var students = new[]
            {
                new Student { Name = "Ahmed Ali", PhoneNumber = "0123456789", RegisteredOn = DateTime.Now },
                new Student { Name = "Sara Mohamed", RegisteredOn = DateTime.Now, Birthday = new DateTime(2000, 5, 20) },
                new Student { Name = "Omar Hassan", RegisteredOn = DateTime.Now }
            };

            var courses = new[]
            {
                new Course { Name = "C# Basics", Description = "Intro to C#", StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(1), Price = 200 },
                new Course { Name = "Databases", Description = "SQL & EF Core", StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(2), Price = 300 }
            };

            context.Students.AddRange(students);
            context.Courses.AddRange(courses);
            context.SaveChanges();

            var resources = new[]
            {
                new Resource { Name = "C# Slides", Url = "http://example.com/slides", ResourceType = ResourceType.Presentation, CourseId = courses[0].CourseId },
                new Resource { Name = "DB Video", Url = "http://example.com/video", ResourceType = ResourceType.Video, CourseId = courses[1].CourseId }
            };

            context.Resources.AddRange(resources);
            context.SaveChanges();

            var homeworks = new[]
            {
                new Homework { Content = "http://example.com/hw1.zip", ContentType = ContentType.Zip, SubmissionTime = DateTime.Now, StudentId = students[0].StudentId, CourseId = courses[0].CourseId },
                new Homework { Content = "http://example.com/hw2.pdf", ContentType = ContentType.Pdf, SubmissionTime = DateTime.Now, StudentId = students[1].StudentId, CourseId = courses[1].CourseId }
            };

            context.Homeworks.AddRange(homeworks);
            context.SaveChanges();
        }
    }
}
