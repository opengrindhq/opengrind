class Solution {
    public int[] minCostWindows(int[] heights, int k) {
        int n = heights.length;
        int size = 0;
        for (int height : heights) {
            size = Math.max(size, height);
        }
        int[] count = new int[size + 1];    // Fenwick tree: how many of the window's piles each block holds
        long[] total = new long[size + 1];  // Fenwick tree: how many dominoes those piles have
        long windowSum = 0;
        int rank = (k + 1) / 2;
        int topStep = Integer.highestOneBit(size);
        int[] result = new int[n - k + 1];
        for (int i = 0; i < n; i++) {
            int entering = heights[i];
            for (int j = entering; j <= size; j += j & -j) {
                count[j]++;
                total[j] += entering;
            }
            windowSum += entering;
            int start = i - k + 1;
            if (start > 0) {
                int leaving = heights[start - 1];
                for (int j = leaving; j <= size; j += j & -j) {
                    count[j]--;
                    total[j] -= leaving;
                }
                windowSum -= leaving;
            }
            if (start >= 0) {
                // Skip every block that ends before the middle pile.
                int need = rank;
                int pos = 0;
                for (int step = topStep; step > 0; step >>= 1) {
                    int nxt = pos + step;
                    if (nxt <= size && count[nxt] < need) {
                        pos = nxt;
                        need -= count[nxt];
                    }
                }
                long level = pos + 1;
                // Price the piles at or below the level, then the piles above it.
                long lowCount = 0, lowSum = 0;
                for (int j = (int) level; j > 0; j -= j & -j) {
                    lowCount += count[j];
                    lowSum += total[j];
                }
                long highCount = k - lowCount;
                long highSum = windowSum - lowSum;
                long raiseCost = level * lowCount - lowSum;
                long lowerCost = highSum - level * highCount;
                long cost = raiseCost + lowerCost;
                result[start] = (int) cost;
            }
        }
        return result;
    }
}
