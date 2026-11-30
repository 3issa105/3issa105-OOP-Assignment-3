using System.Diagnostics;

namespace RefactoringLab.Part03.BlockedUsers;

public static class BlockedUserChecker
{
    public static int CountBlocked(IEnumerable<int> blockedIds, int[] requestIds)
    {
        var blockedSet = blockedIds as HashSet<int> ?? new HashSet<int>(blockedIds);
        var blocked = 0;
        foreach (var id in requestIds)
        {
            if (blockedSet.Contains(id))
                blocked++;
        }
        return blocked;
    }

    public static HashSet<int> BuildBlockedIds(int count)
    {
        var set = new HashSet<int>(count);
        for (var i = 0; i < count; i++)
            set.Add(i);
        return set;
    }

    public static int[] BuildRequestIds(int count, int maxId, int seed = 42)
    {
        var rnd = new Random(seed);
        var ids = new int[count];
        for (var i = 0; i < count; i++)
            ids[i] = rnd.Next(maxId);
        return ids;
    }

    public static long MeasureMs(IEnumerable<int> blockedIds, int[] requestIds, out int found)
    {
        var sw = Stopwatch.StartNew();
        found = CountBlocked(blockedIds, requestIds);
        sw.Stop();
        return sw.ElapsedMilliseconds;
    }
}
