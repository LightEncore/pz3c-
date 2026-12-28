using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudyTasks;

namespace Tests
{
    [TestClass]
    public class StateTests
    {
        [TestMethod]
        public void Create_FromIssued_Issued()
        {
            // Arrange
            var t = new StudyTask("Тест");
            // Act
            // Assert
            Assert.AreEqual("Видано", t.State.Name);
        }

        [TestMethod]
        public void Complete_FromIssued_Done()
        {
            // Arrange
            var t = new StudyTask("Тест");
            // Act
            t.Complete();
            // Assert
            Assert.AreEqual("Виконано", t.State.Name);
        }

        [TestMethod]
        public void Expire_FromIssued_NotDone()
        {
            // Arrange
            var t = new StudyTask("Тест");
            // Act
            t.Expire();
            // Assert
            Assert.AreEqual("Не виконано", t.State.Name);
        }

        [TestMethod]
        public void Submit_FromDone_Submitted()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            // Act
            t.Submit();
            // Assert
            Assert.AreEqual("Здано на перевірку", t.State.Name);
        }

        [TestMethod]
        public void Expire_FromDone_NotDone()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            // Act
            t.Expire();
            // Assert
            Assert.AreEqual("Не виконано", t.State.Name);
        }

        [TestMethod]
        public void Check_FromSubmitted_Checked()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            t.Submit();
            // Act
            t.Check();
            // Assert
            Assert.AreEqual("Перевірено", t.State.Name);
        }

        [TestMethod]
        public void Submit_FromChecked_Resubmitted()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            t.Submit();
            t.Check();
            // Act
            t.Submit();
            // Assert
            Assert.AreEqual("Повторно вислано на перевірку", t.State.Name);
        }

        [TestMethod]
        public void Check_FromResubmitted_Checked()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            t.Submit();
            t.Check();
            t.Submit();
            // Act
            t.Check();
            // Assert
            Assert.AreEqual("Перевірено", t.State.Name);
        }

        [TestMethod]
        public void Submit_FromIssued_Throws()
        {
            // Arrange
            var t = new StudyTask("Тест");
            // Act
            Action act = () => t.Submit();
            // Assert
            Assert.ThrowsException<InvalidOperationException>(act);
        }

        [TestMethod]
        public void Check_FromIssued_Throws()
        {
            // Arrange
            var t = new StudyTask("Тест");
            // Act
            Action act = () => t.Check();
            // Assert
            Assert.ThrowsException<InvalidOperationException>(act);
        }

        [TestMethod]
        public void Complete_FromSubmitted_Throws()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            t.Submit();
            // Act
            Action act = () => t.Complete();
            // Assert
            Assert.ThrowsException<InvalidOperationException>(act);
        }

        [TestMethod]
        public void Expire_FromSubmitted_Throws()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            t.Submit();
            // Act
            Action act = () => t.Expire();
            // Assert
            Assert.ThrowsException<InvalidOperationException>(act);
        }

        [TestMethod]
        public void Check_FromChecked_Throws()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Complete();
            t.Submit();
            t.Check();
            // Act
            Action act = () => t.Check();
            // Assert
            Assert.ThrowsException<InvalidOperationException>(act);
        }

        [TestMethod]
        public void Complete_FromNotDone_Throws()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Expire();
            // Act
            Action act = () => t.Complete();
            // Assert
            Assert.ThrowsException<InvalidOperationException>(act);
        }

        [TestMethod]
        public void Submit_FromNotDone_Throws()
        {
            // Arrange
            var t = new StudyTask("Тест");
            t.Expire();
            // Act
            Action act = () => t.Submit();
            // Assert
            Assert.ThrowsException<InvalidOperationException>(act);
        }
    }
}
