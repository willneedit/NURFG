#if TOOLS
using System.Collections.Generic;
using NUnit.Framework.Interfaces;

namespace NURFG
{
    public class MatchEverythingTestFilter : ITestFilter
    {
        public TNode AddToXml(TNode parentNode, bool recursive) => null;
        public TNode ToXml(bool recursive) => null;

        public bool IsExplicitMatch(ITest test) => true;
        public bool Pass(ITest test) => true;
    }

    public class MatchFailedTestFilter(Dictionary<ITest, ITestResult> testResults) : ITestFilter
    {
        private readonly Dictionary<ITest, ITestResult> _possibleResults = testResults;

        public TNode AddToXml(TNode parentNode, bool recursive) => null;
        public TNode ToXml(bool recursive) => null;

        public bool IsExplicitMatch(ITest test) => true;

        public bool Pass(ITest test)
        {
            // Is a suite, check its children
            if (test.HasChildren) return false;

            // Not run, take it.
            if (!_possibleResults.TryGetValue(test, out ITestResult value))
                return true;

            // In progress, skip it.
            if (value == null) return false;

            TestStatus result = value.ResultState.Status;

            if (result == TestStatus.Failed || result == TestStatus.Inconclusive || result == TestStatus.Skipped)
                return true;

            // Which remains Passed or Warned.
            return false;
        }
    }

    public class MatchDescendantsOfFilter(ITest test) : ITestFilter
    {
        private readonly ITest _possibleParent = test;

        public TNode AddToXml(TNode parentNode, bool recursive) => null;
        public TNode ToXml(bool recursive) => null;

        public bool IsExplicitMatch(ITest test) => IsDescendantOf(_possibleParent, test);
        public bool Pass(ITest test) => IsDescendantOf(_possibleParent, test);

        private static bool IsDescendantOf(ITest possibleParent, ITest possibleChild)
        {
            if (possibleChild == possibleParent)
                return true;

            if (possibleChild.Parent == null)
                return false;

            return IsDescendantOf(possibleParent, possibleChild.Parent);
        }
    }
}
#endif