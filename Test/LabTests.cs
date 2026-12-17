
using System;
using System.Diagnostics;
using System.IO;
using NUnit.Framework;

[TestFixture]
public class LabTests
{
    private static string appPath = "";

    [OneTimeSetUp]
    public void Setup()
    {
        string projectDirectory = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory,
            @"..\..\..\..\Lab\bin\Debug\net10.0"));

        appPath = Path.Combine(projectDirectory, "Lab.dll");

        Assert.That(File.Exists(appPath), Is.True,
            "Не найден файл Lab.dll: " + appPath);
    }

    private static string RunProgram(string input)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add(appPath);

        using (Process process = new Process())
        {
            process.StartInfo = startInfo;
            process.Start();

            process.StandardInput.Write(input);
            process.StandardInput.Close();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            if (!process.WaitForExit(10000))
            {
                process.Kill();
                throw new Exception("Превышено время выполнения.");
            }

            Assert.That(process.ExitCode, Is.EqualTo(0),
                "Ошибка запуска: " + error);

            return output;
        }
    }

    private static void CheckTest(
        string name,
        string input,
        string expectedCount,
        string expectedIndexes,
        string expectedError = "")
    {
        string output = RunProgram(input);

        Assert.That(
            output.Contains("RESULT_COUNT=" + expectedCount),
            Is.True,
            name + ": неверное количество элементов.\n" + output);

        Assert.That(
            output.Contains("RESULT_INDICES=" + expectedIndexes),
            Is.True,
            name + ": неверные индексы.\n" + output);

        if (!string.IsNullOrEmpty(expectedError))
        {
            Assert.That(
                output.Contains(expectedError),
                Is.True,
                name + ": не найдено сообщение об ошибке.\n" + output);
        }
    }

    [Test]
    public void NormalArray()
    {
        CheckTest("Обычный массив",
            "5\n1\n6\n3\n8\n2\n5\n",
            "2", "1,3");
    }

    [Test]
    public void AllElementsGreaterThanC()
    {
        CheckTest("Все элементы больше C",
            "3\n10\n20\n30\n5\n",
            "3", "0,1,2");
    }

    [Test]
    public void NoElementsGreaterThanC()
    {
        CheckTest("Нет элементов больше C",
            "4\n1\n2\n3\n4\n10\n",
            "0", "");
    }


    [Test]
    public void NegativeNumbers()
    {
        CheckTest("Отрицательные числа",
            "4\n-5\n-2\n-8\n0\n-6\n",
            "3", "0,1,3");
    }

    [Test]
    public void OneElementGreaterThanC()
    {
        CheckTest("Один элемент больше C",
            "1\n10\n5\n",
            "1", "0");
    }

    [Test]
    public void OneElementEqualToC()
    {
        CheckTest("Один элемент равен C",
            "1\n5\n5\n",
            "0", "");
    }

    [Test]
    public void BoundaryValues()
    {
        CheckTest("Граничные значения",
            "3\n-1000000\n0\n1000000\n-1000000\n",
            "2", "1,2");
    }

    [Test]
    public void CIsMaximum()
    {
        CheckTest("C равно максимуму",
            "2\n999999\n1000000\n1000000\n",
            "0", "");
    }

    [Test]
    public void CIsMinimum()
    {
        CheckTest("C равно минимуму",
            "2\n-1000000\n-999999\n-1000000\n",
            "1", "1");
    }

    [Test]
    public void InvalidArraySize()
    {
        CheckTest("Нулевой размер массива",
            "0\n2\n10\n20\n5\n",
            "2", "0,1", "ERROR");
    }

    [Test]
    public void InvalidArrayElement()
    {
        CheckTest("Недопустимый элемент",
            "1\n1000001\n7\n5\n",
            "1", "0", "ERROR");
    }

    [Test]
    public void InvalidC()
    {
        CheckTest("Недопустимое C",
            "1\n7\n1000001\n5\n",
            "1", "0", "ERROR");
    }

    [Test]
    public void InvalidTextInput()
    {
        CheckTest("Ввод букв вместо числа",
            "abc\n2\n10\n20\n5\n",
            "2", "0,1", "ERROR");
    }

    [Test]
    public void FractionalInput()
    {
        CheckTest("Ввод дробного числа",
            "1\n3.5\n7\n5\n",
            "1", "0", "ERROR");
    }

    [Test]
    public void NegativeArraySize()
    {
        CheckTest("Отрицательный размер массива",
            "-2\n2\n10\n20\n5\n",
            "2", "0,1", "ERROR");
    }
}
