using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentPerformanceApp.Models;
using StudentPerformanceApp.Services;
using System;
using System.Collections.Generic;

namespace StudentPerformanceApp.Tests
{
    [TestClass]
    public class UnitTeszt_H44ZL3
    {
        [TestMethod]
        public void CalculateWeightedAverage_NullInput()
        {
            var evaluator = new StudentPerformanceEvaluator();
            List<CourseRecord> nullList = null;

            try
            {
                evaluator.CalculateWeightedAverage(nullList);
                Assert.Fail("Hibás teszt: null nem megengedett"); 
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Sikeres teszt!");
            }
        }

        [TestMethod]
        public void CalculateWeightedAverage_EmptyList()
        {
            var evaluator = new StudentPerformanceEvaluator();
            var emptyList = new List<CourseRecord>();

            try
            {
                evaluator.CalculateWeightedAverage(emptyList);
                Assert.Fail("Hibás teszt: üres lista nem megengedett");  
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Sikeres teszt!");
            }
        }

        [TestMethod]
        public void CalculateWeightedAverage_GradeTooLow()
        {
            var evaluator = new StudentPerformanceEvaluator();
            var invalidList = new List<CourseRecord>
            {
                new CourseRecord {Grade = 0, Credit = 5}
            };

            try
            {
                evaluator.CalculateWeightedAverage(invalidList);
                Assert.Fail("Hibás teszt: érdemjegy csak 1 és 5 között lehetséges");  
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Sikeres teszt!");
            }
        }

        [TestMethod]
        public void CalculateWeightedAverage_GradeTooHigh()
        {
            var evaluator = new StudentPerformanceEvaluator();
            var invalidList = new List<CourseRecord>
            {
                new CourseRecord {Grade = 6, Credit = 5}
            };

            try
            {
                evaluator.CalculateWeightedAverage(invalidList);
                Assert.Fail("Hibás teszt: érdemjegy csak 1 és 5 között lehetséges"); 
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Sikeres teszt!");
            }
        }

        [TestMethod]
        public void CalculateWeightedAverage_CreditZero()
        {
            var evaluator = new StudentPerformanceEvaluator();
            var invalidList = new List<CourseRecord>
            {
                new CourseRecord {Grade = 4, Credit = 0}
            };

            try
            {
                evaluator.CalculateWeightedAverage(invalidList);
                Assert.Fail("Hibás teszt: a kredit értéke csak pozitív lehet");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Sikeres teszt!");
            }
        }

        [TestMethod]
        public void CalculateWeightedAverage_CreditNegative()
        {
            var evaluator = new StudentPerformanceEvaluator();
            var invalidList = new List<CourseRecord>
            {
                new CourseRecord {Grade = 4, Credit = -1}
            };

            try
            {
                evaluator.CalculateWeightedAverage(invalidList);
                Assert.Fail("Hibás teszt: a kredit értéke csak pozitív lehet");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Sikeres teszt!");
            }
        }

        [TestMethod]
        public void CalculateWeightedAverage_CalculatesWell()
        {
            var evaluator = new StudentPerformanceEvaluator();
            var records = new List<CourseRecord>
            {
                new CourseRecord {Grade = 5, Credit = 1},
                new CourseRecord {Grade = 2, Credit = 2}
            };

            double result = evaluator.CalculateWeightedAverage(records);
            Assert.AreEqual(3.0, result, 0.01, "Sikeres teszt!");
        }

        [TestMethod]
        public void DetermineClassification_Grading()
        {
            var evaluator = new StudentPerformanceEvaluator();
            double average = 2.0;

            string result = evaluator.DetermineClassification(average);

            Assert.AreEqual("Elégtelen", result);
        }

        [TestMethod]
        public void DetermineClassification_Grading2()
        {
            var evaluator = new StudentPerformanceEvaluator();
            double average = 3.5;

            string result = evaluator.DetermineClassification(average);

            Assert.AreEqual("Közepes", result);
        }

        [TestMethod]
        public void DetermineClassification_Grading3()
        {
            var evaluator = new StudentPerformanceEvaluator();
            double average = 4.5;

            string result = evaluator.DetermineClassification(average);

            Assert.AreEqual("Jó", result);
        }

        [TestMethod]
        public void DetermineClassification_Grading4()
        {
            var evaluator = new StudentPerformanceEvaluator();
            double average = 4.6;

            string result = evaluator.DetermineClassification(average);

            Assert.AreEqual("Kiváló", result);
        }

        [TestMethod]
        public void ScholarshipEvaluator_NegativeFailedSubject()
        {
            var evaluator = new ScholarshipEvaluator();
            double validAverage = 4.0;
            int invalidFailedSubjects = -1;

            try
            {
                evaluator.IsEligible(validAverage, invalidFailedSubjects);
                Assert.Fail("Hibás teszt: a bukott tárgyak száma nem lehet negatív");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("Negatív bukás.", ex.Message);
            }
        }

        [TestMethod]
        public void ScholarshipEvaluator_LowAverage()
        {
            var evaluator = new ScholarshipEvaluator();
            double invalidAverage = 3.9;
            int validFailedSubjects = 0;

            bool result = evaluator.IsEligible(invalidAverage, validFailedSubjects);

            Assert.IsFalse(result, "Az átlag nem éri el a 4.0-t");
        }
    }
}