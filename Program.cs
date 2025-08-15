using System;
using System.Collections.Generic;


// كلاس للسؤال أي نوع سؤال 
public abstract class Question : ICloneable, IComparable<Question>
{
    public string Header { get; set; }
    public string Body { get; set; }
    public double Mark { get; set; }

    public Question(string header, string body, double mark)
    {
        Header = header;
        Body = body;
        Mark = mark;
    }


    public abstract void Display();
    public abstract bool CheckAnswer(string answer);
    public abstract string GetCorrectAnswer();

    // دي بتعمل نسخة 
    public object Clone()
    {
        return this.MemberwiseClone();
    }

    public int CompareTo(Question other)
    {
        return this.Mark.CompareTo(other.Mark);
    }

    public override string ToString()
    {
        return $"{Header}: {Body} (Mark: {Mark})";
    }
}

// نوع سؤال (صح أو غلط)
public class TrueFalseQuestion : Question
{
    public bool CorrectAnswer { get; set; }

    public TrueFalseQuestion(string header, string body, double mark, bool correctAnswer)
        : base(header, body, mark)
    {
        CorrectAnswer = correctAnswer;
    }

    public override void Display()
    {
        Console.WriteLine($"{Header}: {Body} (True/False)");
    }

    public override bool CheckAnswer(string answer)
    {
        return bool.TryParse(answer, out bool userAnswer) && userAnswer == CorrectAnswer;

    }

    public override string GetCorrectAnswer()
    {
        return CorrectAnswer.ToString();
    }
}


// نوع سؤال اختياري
public class MCQQuestion : Question
{
    public List<string> Choices { get; set; }
    public int CorrectChoiceIndex { get; set; }

    public MCQQuestion(string header, string body, double mark, List<string> choices, int correctChoiceIndex)
        : base(header, body, mark)
    {
        Choices = choices;
        CorrectChoiceIndex = correctChoiceIndex;
    }

    public override void Display()
    {
        Console.WriteLine($"{Header}: {Body}");
        for (int i = 0; i < Choices.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Choices[i]}");

        }
    }

    public override bool CheckAnswer(string answer)
    {
        return int.TryParse(answer, out int choice) && choice - 1 == CorrectChoiceIndex;

    }

    public override string GetCorrectAnswer()
    {
        return Choices[CorrectChoiceIndex];
    }
}

// كلاس أساسي لأي امتحان
public abstract class Exam
{
    public List<Question> Questions { get; set; } = new List<Question>();
    public abstract void ShowExam();
    public abstract void ShowResult();
}


// امتحان نهائي
public class FinalExam : Exam
{
    private Dictionary<Question, string> StudentAnswers = new Dictionary<Question, string>();


    public override void ShowExam()
    {
        Console.WriteLine("=== Final Exam ===");
        foreach (var q in Questions)
        {
            q.Display();
            Console.Write("Answer: ");
            string answer = Console.ReadLine();
            StudentAnswers[q] = answer;
        }
    }

    public override void ShowResult()
    {
        Console.WriteLine("\n=== Final Exam Result ===");
        double totalMarks = 0;
        double obtainedMarks = 0;
        foreach (var q in Questions)
        {
            totalMarks += q.Mark;
            bool correct = q.CheckAnswer(StudentAnswers[q]);
            if (correct) obtainedMarks += q.Mark;


            Console.WriteLine($"{q}\nYour Answer: {StudentAnswers[q]} | Correct Answer: {q.GetCorrectAnswer()} | {(correct ? "Correct" : "Wrong")}");
            Console.WriteLine();
        }
        Console.WriteLine($"Grade: {obtainedMarks}/{totalMarks}");
    }
}


// امتحان عملي
public class PracticalExam : Exam
{
    public override void ShowExam()
    {
        Console.WriteLine("=== Practical Exam ===");
        foreach (var q in Questions)
        {
            q.Display();
            Console.Write("Answer: ");
            Console.ReadLine();
        }
    }

    public override void ShowResult()
    {
        Console.WriteLine("\n=== Practical Exam Correct Answers ===");
        foreach (var q in Questions)
        {
            Console.WriteLine($"{q.Body} -> {q.GetCorrectAnswer()}");

        }
    }
}


// كلاس المادة الدراسية
public class Subject
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public Exam Exam { get; set; }

    public Subject(int id, string name, Exam exam)
    {
        SubjectId = id;
        SubjectName = name;
        Exam = exam;
    }

    public void CreateExam()
    {
        Exam.ShowExam();
        Exam.ShowResult();
    }

    public override string ToString()
    {
        return $"{SubjectId} - {SubjectName}";
    }
}



}


