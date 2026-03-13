using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

enum Menu
{
	RegisterStudent = 1,
	EnrollSubjects,
	EnterGrades,
	ShowGrades,
	Exit
}

class Subject
{
	public string SubjectID;
	public string SubjectName;
	public int Grade;
}

class Student
{
	public string FirstName;
	public string MiddleInitial;
	public string LastName;
	public string Birthdate;
	public int Age;
	public string Address;
	public string Contact;
	public string Course;
	public int Year;

	public List<Subject> Subjects = new List<Subject>();
}

class Program
{
	static List<Student> students = new List<Student>();

	static string txtFile = "students.txt";
	static string jsonFile = "students.json";

	static void Main()
	{
		LoadFromJson();

		while (true)
		{
			Console.Clear();

			Console.WriteLine("╔════════════════════════════╗");
			Console.WriteLine("║         Main Menu          ║");
			Console.WriteLine("║ 1. Register Student        ║");
			Console.WriteLine("║ 2. Enroll Student Subjects ║");
			Console.WriteLine("║ 3. Enter Grades            ║");
			Console.WriteLine("║ 4. Show Grade by Student   ║");
			Console.WriteLine("║ 5. Exit                    ║");
			Console.WriteLine("╚════════════════════════════╝");

			Console.Write("Enter Choice: ");

			int choice;

			if (!int.TryParse(Console.ReadLine(), out choice))
			{
				Console.WriteLine("Invalid input.");
				Console.ReadKey();
				continue;
			}

			Menu menu = (Menu)choice;

			switch (menu)
			{
				case Menu.RegisterStudent:
					RegisterStudent();
					break;

				case Menu.EnrollSubjects:
					EnrollSubjects();
					break;

				case Menu.EnterGrades:
					EnterGrades();
					break;

				case Menu.ShowGrades:
					ShowGrades();
					break;

				case Menu.Exit:
					return;

				default:
					Console.WriteLine("Invalid choice.");
					break;
			}

			Console.WriteLine("\nPress any key...");
			Console.ReadKey();
		}
	}


	static bool ValidName(string name)
	{
		for (int i = 0; i < name.Length; i++)
		{
			if (char.IsDigit(name[i]))
				return false;
		}
		return true;
	}

	static int CalculateAge(DateTime birth)
	{
		DateTime today = DateTime.Today;
		int age = today.Year - birth.Year;

		if (birth.Date > today.AddYears(-age))
			age--;

		return age;
	}

	static void RegisterStudent()
	{
		Student s = new Student();

		while (true)
		{
			Console.Write("First Name: ");
			string input = Console.ReadLine();

			if (ValidName(input))
			{
				s.FirstName = input;
				break;
			}
			else
				Console.WriteLine("Name cannot contain numbers.");
		}

		while (true)
		{
			Console.Write("Middle Initial: ");
			string input = Console.ReadLine();

			if (ValidName(input))
			{
				s.MiddleInitial = input;
				break;
			}
			else
				Console.WriteLine("Invalid input.");
		}

		while (true)
		{
			Console.Write("Last Name: ");
			string input = Console.ReadLine();

			if (ValidName(input))
			{
				s.LastName = input;
				break;
			}
			else
				Console.WriteLine("Name cannot contain numbers.");
		}

		DateTime birth;

		while (true)
		{
			Console.Write("Birthdate (yyyy-mm-dd): ");

			if (DateTime.TryParse(Console.ReadLine(), out birth))
				break;

			Console.WriteLine("Invalid date format.");
		}

		s.Birthdate = birth.ToShortDateString();
		s.Age = CalculateAge(birth);

		Console.WriteLine("Calculated Age: " + s.Age);

		Console.Write("Address: ");
		s.Address = Console.ReadLine();

		Console.Write("Contact Number: ");
		s.Contact = Console.ReadLine();

		Console.Write("Course: ");
		s.Course = Console.ReadLine();

		while (true)
		{
			Console.Write("Year: ");
			int year;

			if (int.TryParse(Console.ReadLine(), out year))
			{
				s.Year = year;
				break;
			}

			Console.WriteLine("Invalid year.");
		}

		students.Add(s);

		SaveFiles();

		Console.WriteLine("Student Registered Successfully!");
	}

	static Student FindStudent()
	{
		Console.Write("Enter Last Name: ");
		string lname = Console.ReadLine();

		foreach (Student s in students)
		{
			if (s.LastName.ToLower() == lname.ToLower())
				return s;
		}

		return null;
	}

	static void EnrollSubjects()
	{
		Student s = FindStudent();

		if (s == null)
		{
			Console.WriteLine("Student not found.");
			return;
		}

		int count;

		Console.Write("How many subjects (max 9): ");

		if (!int.TryParse(Console.ReadLine(), out count))
			return;

		if (count > 9)
			count = 9;

		for (int i = 0; i < count; i++)
		{
			Subject sub = new Subject();

			Console.Write("Subject ID: ");
			sub.SubjectID = Console.ReadLine();

			Console.Write("Subject Name: ");
			sub.SubjectName = Console.ReadLine();

			sub.Grade = 0;

			s.Subjects.Add(sub);
		}

		SaveFiles();

		Console.WriteLine("Subjects Enrolled!");
	}

	static void EnterGrades()
	{
		Student s = FindStudent();

		if (s == null)
		{
			Console.WriteLine("Student not found.");
			return;
		}

		foreach (Subject sub in s.Subjects)
		{
			int grade;

			while (true)
			{
				Console.Write($"Enter grade for {sub.SubjectName}: ");

				if (int.TryParse(Console.ReadLine(), out grade))
				{
					sub.Grade = grade;
					break;
				}

				Console.WriteLine("Invalid grade.");
			}
		}

		SaveFiles();

		Console.WriteLine("Grades Saved!");
	}


	static void ShowGrades()
	{
		Student s = FindStudent();

		if (s == null)
		{
			Console.WriteLine("Student not found.");
			return;
		}

		Console.WriteLine($"\n{s.FirstName} {s.MiddleInitial}. {s.LastName}");
		Console.WriteLine("Subjects:");

		foreach (Subject sub in s.Subjects)
		{
			Console.WriteLine($"{sub.SubjectID} - {sub.SubjectName} : {sub.Grade}");
		}
	}

	static void SaveFiles()
	{
		SaveToTxt();
		SaveToJson();
	}

	static void SaveToTxt()
	{
		using (StreamWriter sw = new StreamWriter(txtFile))
		{
			foreach (Student s in students)
			{
				sw.WriteLine($"{s.FirstName},{s.MiddleInitial},{s.LastName},{s.Birthdate},{s.Age},{s.Address},{s.Contact},{s.Course},{s.Year}");

				foreach (Subject sub in s.Subjects)
				{
					sw.WriteLine($"{sub.SubjectID},{sub.SubjectName},{sub.Grade}");
				}

				sw.WriteLine("----");
			}
		}
	}

	static void SaveToJson()
	{
		string json = JsonSerializer.Serialize(students);
		File.WriteAllText(jsonFile, json);
	}

	static void LoadFromJson()
	{
		if (File.Exists(jsonFile))
		{
			string json = File.ReadAllText(jsonFile);

			if (json.Length > 0)
			{
				students = JsonSerializer.Deserialize<List<Student>>(json);
			}
		}
	}
}