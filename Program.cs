using Infrastructure.Repositories;

var courseRepository = new CourseRepository();
var groupRepository = new GroupRepository();

while (true)
{
    Console.WriteLine("\n===== STUDENT PROJECT =====");
    Console.WriteLine("1. Show all courses");
    Console.WriteLine("2. Show all groups");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    var choice = Console.ReadLine();

    if (choice == "1")
    {
        var courses = courseRepository.GetAllCourses();

        foreach (var course in courses)
        {
            Console.WriteLine($"Id: {course.Id}, Name: {course.Name}, Duration: {course.DurationWeeks}, Price: {course.Price}");
        }
    }
    else if (choice == "2")
    {
        var groups = groupRepository.GetAllGroups();

        foreach (var group in groups)
        {
            Console.WriteLine($"Id: {group.Id}, Name: {group.Name}, Max students: {group.MaxStudents}, CourseId: {group.CourseId}");
        }
    }
    else if (choice == "0")
    {
        break;
    }
    else
    {
        Console.WriteLine("Wrong choice. Try again.");
    }
}
