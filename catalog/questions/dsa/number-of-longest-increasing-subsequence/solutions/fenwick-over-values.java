import java.util.*;

class Solution {
    private int m;
    // Block i covers the last (i & -i) of the ranks 1..i. It keeps the longest length there, and its ways.
    private int[] bestLen;
    private long[] bestCnt;

    // The longest length over ranks 1..i, and its ways.
    private long[] query(int i) {
        long length = 0, count = 0;
        for (; i > 0; i -= i & -i) {
            if (bestLen[i] > length) {
                length = bestLen[i];
                count = bestCnt[i];
            } else if (bestLen[i] == length) {
                count += bestCnt[i];
            }
        }
        return new long[] {length, count};
    }

    // Tell every block that covers rank i.
    private void update(int i, int length, long count) {
        for (; i <= m; i += i & -i) {
            if (length > bestLen[i]) {
                bestLen[i] = length;
                bestCnt[i] = count;
            } else if (length == bestLen[i]) {
                bestCnt[i] += count;
            }
        }
    }

    public int countLongestIncreasing(int[] nums) {
        int[] values = Arrays.stream(nums).sorted().distinct().toArray();
        m = values.length;
        bestLen = new int[m + 1];
        bestCnt = new long[m + 1];

        for (int x : nums) {
            int r = Arrays.binarySearch(values, x) + 1;
            long[] prev = query(r - 1); // smaller values only
            int prevLen = (int) prev[0];
            long prevCnt = prev[1];
            int newLen = prevLen == 0 ? 1 : prevLen + 1;
            long newCnt = prevLen == 0 ? 1 : prevCnt;
            update(r, newLen, newCnt);
        }
        return (int) query(m)[1];
    }
}
