using System;

namespace SeleniumLearning
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            Console.WriteLine("Setup Method Execution");
        }

        [Test]
        public void Test1()
        {
            Console.WriteLine("Frst Test Method Execution");
        }

        [Test]
        public void Test2()
        {
            Console.WriteLine("2nd Test Method Execution");
        }

        [TearDown]
        public void CloseBrowser()
        {
            Console.WriteLine("TearDown Method");
        }
    }
}