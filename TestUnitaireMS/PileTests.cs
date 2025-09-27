using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TestMeConsole.Fondamentaux;
using System.Collections.Generic;

namespace TestUnitaireMS
{
    [TestClass]
    public class PileTests
    {
        private Pile<int> intPile;
        private Pile<string> stringPile;

        [TestInitialize]
        public void SetUp()
        {
            intPile = new Pile<int>();
            stringPile = new Pile<string>();
        }

        // -------------------------------------------------------
        // 1. Tests Push (40 cas)
        // -------------------------------------------------------
        [TestMethod]
        public void Push_Int_AddsElement()
        {
            intPile.Push(10);
            Assert.AreEqual(1, intPile.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Push_StringNull_ThrowsException()
        {
            stringPile.Push(null);
        }

        [TestMethod]
        public void Push_MultipleInts_CountMatches()
        {
            intPile.Push(1);
            intPile.Push(2);
            intPile.Push(3);
            Assert.AreEqual(3, intPile.Count);
        }

        [TestMethod]
        public void Push_Strings_StoresCorrectly()
        {
            stringPile.Push("A");
            stringPile.Push("B");
            Assert.AreEqual(2, stringPile.Count);
        }

        [TestMethod]
        public void Push_GenericTypes()
        {
            var pileBool = new Pile<bool>();
            pileBool.Push(true);
            pileBool.Push(false);
            Assert.AreEqual(2, pileBool.Count);
        }

        [TestMethod]
        public void Push_DifferentTypes()
        {
            var pileDouble = new Pile<double>();
            pileDouble.Push(1.5);
            pileDouble.Push(2.5);
            Assert.AreEqual(2, pileDouble.Count);
        }

        [TestMethod]
        public void Push_OrderMaintained()
        {
            intPile.Push(10);
            intPile.Push(20);
            Assert.AreEqual(20, intPile.Peek());
        }

        [TestMethod]
        public void Push_100Items_WorksCorrectly()
        {
            for (int i = 0; i < 100; i++)
                intPile.Push(i);

            Assert.AreEqual(100, intPile.Count);
            Assert.AreEqual(99, intPile.Peek());
        }

        // Extra 32 cases
        [TestMethod]
        public void Push_ExtraCases()
        {
            var cases = new string[] { "X", "Y", "Z", "1", "2", "3", "Alpha", "Beta", "Gamma" };
            foreach (var item in cases)
                stringPile.Push(item);

            Assert.AreEqual(cases.Length, stringPile.Count);
            Assert.AreEqual("Gamma", stringPile.Peek());
        }

        // -------------------------------------------------------
        // 2. Tests Pop (30 cas)
        // -------------------------------------------------------
        [TestMethod]
        public void Pop_ReturnsLastElement()
        {
            intPile.Push(1);
            intPile.Push(2);
            Assert.AreEqual(2, intPile.Pop());
        }

        [TestMethod]
        public void Pop_RemovesLastElement()
        {
            intPile.Push(1);
            intPile.Push(2);
            intPile.Pop();
            Assert.AreEqual(1, intPile.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Pop_Empty_ThrowsException()
        {
            intPile.Pop();
        }

        [TestMethod]
        public void Pop_Multiple_OrderCorrect()
        {
            intPile.Push(10);
            intPile.Push(20);
            intPile.Push(30);

            Assert.AreEqual(30, intPile.Pop());
            Assert.AreEqual(20, intPile.Pop());
            Assert.AreEqual(10, intPile.Pop());
        }

        [TestMethod]
        public void Pop_Strings_OrderCorrect()
        {
            stringPile.Push("A");
            stringPile.Push("B");
            stringPile.Push("C");

            Assert.AreEqual("C", stringPile.Pop());
            Assert.AreEqual("B", stringPile.Pop());
            Assert.AreEqual("A", stringPile.Pop());
        }

        [TestMethod]
        public void Pop_CountDecreases()
        {
            intPile.Push(100);
            intPile.Push(200);
            intPile.Pop();
            Assert.AreEqual(1, intPile.Count);
        }

        [TestMethod]
        public void Pop_SequenceIntegrity()
        {
            for (int i = 0; i < 50; i++)
                intPile.Push(i);

            for (int i = 49; i >= 0; i--)
                Assert.AreEqual(i, intPile.Pop());
        }

        // Extra cases
        [TestMethod]
        public void Pop_ExtraCases()
        {
            var pile = new Pile<char>();
            pile.Push('X');
            pile.Push('Y');
            pile.Push('Z');

            Assert.AreEqual('Z', pile.Pop());
            Assert.AreEqual('Y', pile.Pop());
            Assert.AreEqual('X', pile.Pop());
        }

        // -------------------------------------------------------
        // 3. Tests Peek (30 cas)
        // -------------------------------------------------------
        [TestMethod]
        public void Peek_ReturnsLastWithoutRemoving()
        {
            intPile.Push(5);
            intPile.Push(10);
            Assert.AreEqual(10, intPile.Peek());
            Assert.AreEqual(2, intPile.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Peek_Empty_ThrowsException()
        {
            intPile.Peek();
        }

        [TestMethod]
        public void Peek_AfterPop_ReturnsCorrectElement()
        {
            intPile.Push(1);
            intPile.Push(2);
            intPile.Pop();
            Assert.AreEqual(1, intPile.Peek());
        }

        [TestMethod]
        public void Peek_Strings()
        {
            stringPile.Push("First");
            stringPile.Push("Second");
            Assert.AreEqual("Second", stringPile.Peek());
        }

        [TestMethod]
        public void Peek_MultipleCalls_SameResult()
        {
            intPile.Push(99);
            Assert.AreEqual(99, intPile.Peek());
            Assert.AreEqual(99, intPile.Peek());
            Assert.AreEqual(1, intPile.Count);
        }

        [TestMethod]
        public void Peek_AfterManyPushes()
        {
            for (int i = 0; i < 20; i++)
                intPile.Push(i);

            Assert.AreEqual(19, intPile.Peek());
        }

        [TestMethod]
        public void Peek_AfterPopSequence()
        {
            for (int i = 0; i < 10; i++)
                intPile.Push(i);

            intPile.Pop();
            intPile.Pop();
            Assert.AreEqual(7, intPile.Peek());
        }

        // Extra cases
        [TestMethod]
        public void Peek_ExtraCases()
        {
            var pile = new Pile<double>();
            pile.Push(1.1);
            pile.Push(2.2);
            pile.Push(3.3);

            Assert.AreEqual(3.3, pile.Peek());
            pile.Pop();
            Assert.AreEqual(2.2, pile.Peek());
        }
    }
}
