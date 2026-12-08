class Solution {
    public int[] minCostWindows(int[] heights, int k) {
        int size = 100000;
        int[] count = new int[size + 1];
        long[] total = new long[size + 1];
        int n = heights.length;
        int[] result = new int[n - k + 1];
        long windowSum = 0;
        int targetRank = (k + 1) / 2;
        for (int i = 0; i < n; i++) {
            int h = heights[i];
            for (int j = h; j <= size; j += j & -j) {
                count[j]++;
                total[j] += h;
            }
            windowSum += h;
            if (i >= k) {
                int old = heights[i - k];
                for (int j = old; j <= size; j += j & -j) {
                    count[j]--;
                    total[j] -= old;
                }
                windowSum -= old;
            }
            if (i >= k - 1) {
                int rank = targetRank;
                int pos = 0;
                for (int step = 1 << 16; step > 0; step >>= 1) {
                    int nxt = pos + step;
                    if (nxt <= size && count[nxt] < rank) {
                        pos = nxt;
                        rank -= count[nxt];
                    }
                }
                long m = pos + 1;
                long c = 0, s = 0;
                for (int j = (int) m; j > 0; j -= j & -j) {
                    c += count[j];
                    s += total[j];
                }
                result[i - k + 1] = (int) (m * c - s + (windowSum - s) - m * (k - c));
            }
        }
        return result;
    }
}
