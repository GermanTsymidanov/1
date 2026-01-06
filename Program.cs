using System;
using System.Collections.Generic;

// STUDENT CLASS
class Student
{
    public string Name;
    public double AverageMark;

    public event Action LectureMissed;
    public event Action AutomatReceived;
    public event Action ScholarshipAwarded;

    public void CheckTime()
    {
        TimeSpan lectureTime = new TimeSpan(16, 45, 0);

        if (DateTime.Now.TimeOfDay > lectureTime)
        {
            if (LectureMissed != null)
                LectureMissed();
        }
    }

    public void ReceiveMark(int mark)
    {
        if (mark == 100)
        {
            if (AutomatReceived != null)
                AutomatReceived();
        }
    }

    public void CheckScholarship()
    {
        if (AverageMark >= 10)
        {
            if (ScholarshipAwarded != null)
                ScholarshipAwarded();
        }
    }
}

// GROUP CLASS
class Group
{
    public List<Student> Students = new List<Student>();

    public event Action GroupPartyPlanned;
    public event Action SessionSurvived;

    public void CheckSession()
    {
        bool allPassed = true;

        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].AverageMark < 10)
            {
                allPassed = false;
                break;
            }
        }

        if (allPassed)
        {
            if (GroupPartyPlanned != null)
                GroupPartyPlanned();

            if (SessionSurvived != null)
                SessionSurvived();
        }
    }
}

// MAIN PROGRAM
class Program
{
    static void Main(string[] args)
    {
        Student student = new Student();
        student.Name = "Ivan";
        student.AverageMark = 10.5;

        student.LectureMissed += OnLectureMissed;
        student.AutomatReceived += OnAutomatReceived;
        student.ScholarshipAwarded += OnScholarshipAwarded;

        student.CheckTime();
        student.ReceiveMark(100);
        student.CheckScholarship();

        Console.WriteLine();

        Group group = new Group();

        group.GroupPartyPlanned += OnGroupPartyPlanned;
        group.SessionSurvived += OnSessionSurvived;

        group.Students.Add(new Student { AverageMark = 11 });
        group.Students.Add(new Student { AverageMark = 10 });

        group.CheckSession();

        Console.ReadLine();
    }

    static void OnLectureMissed()
    {
        Console.WriteLine("You are late. Turn on the online stream.");
    }

    static void OnAutomatReceived()
    {
        Console.WriteLine("You received an automatic pass. You can celebrate with coffee.");
    }

    static void OnScholarshipAwarded()
    {
        Console.WriteLine("Congratulations. You received a scholarship.");
    }

    static void OnGroupPartyPlanned()
    {
        Console.WriteLine("All students passed with excellent results. Pizza for everyone.");
    }

    static void OnSessionSurvived()
    {
        Console.WriteLine("The session is finished. Time to rest in the park.");
    }
}
