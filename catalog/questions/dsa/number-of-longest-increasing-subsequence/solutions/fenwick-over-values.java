class Solution {
    public int countLongestIncreasing(int[] nums) {
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int[] values = new int[sorted.length];
        int m = 0;
        for (int v : sorted) {
            if (m == 0 || values[m - 1] != v) values[m++] = v;
        }
        int[] bestLen = new int[m + 1];
        long[] bestCount = new long[m + 1];

        for (int x : nums) {
            int rank = Arrays.binarySearch(values, 0, m, x) + 1;
            int len = 0;
            long cnt = 0;
            for (int i = rank - 1; i > 0; i -= i & -i) {
                if (bestLen[i] > len) {
                    len = bestLen[i];
                    cnt = bestCount[i];
                } else if (bestLen[i] == len) {
                    cnt += bestCount[i];
                }
            }
            int newLen = len == 0 ? 1 : len + 1;
            long newCnt = len == 0 ? 1 : cnt;
            for (int i = rank; i <= m; i += i & -i) {
                if (newLen > bestLen[i]) {
                    bestLen[i] = newLen;
                    bestCount[i] = newCnt;
                } else if (newLen == bestLen[i]) {
                    bestCount[i] += newCnt;
                }
            }
        }

        int len = 0;
        long cnt = 0;
        for (int i = m; i > 0; i -= i & -i) {
            if (bestLen[i] > len) {
                len = bestLen[i];
                cnt = bestCount[i];
            } else if (bestLen[i] == len) {
                cnt += bestCount[i];
            }
        }
        return (int) cnt;
    }
}
