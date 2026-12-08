class Solution {
    private static void update(int[] count, long[] total, int i, int sign, long value) {
        for (int x = i; x < count.length; x += x & -x) {
            count[x] += sign;
            total[x] += sign * value;
        }
    }

    public long minimumCost(int[] nums, int k, int dist) {
        int m = nums.length - 1;
        final long[] values = new long[m];
        for (int j = 0; j < m; j++) values[j] = nums[j + 1];
        Integer[] order = new Integer[m];
        for (int j = 0; j < m; j++) order[j] = j;
        Arrays.sort(order, (x, y) -> values[x] != values[y] ? Long.compare(values[x], values[y]) : Integer.compare(x, y));
        int[] rank = new int[m];
        for (int r = 0; r < m; r++) rank[order[r]] = r + 1;
        int[] count = new int[m + 1];
        long[] total = new long[m + 1];
        int need = k - 1;
        long best = Long.MAX_VALUE;
        for (int a = 0; a < m - dist; a++) {
            if (a == 0) {
                for (int j = 0; j <= dist; j++) update(count, total, rank[j], 1, values[j]);
            } else {
                update(count, total, rank[a - 1], -1, values[a - 1]);
                update(count, total, rank[a + dist], 1, values[a + dist]);
            }
            int pos = 0, got = 0;
            long acc = 0;
            for (int step = Integer.highestOneBit(m); step > 0; step >>= 1) {
                int nxt = pos + step;
                if (nxt <= m && got + count[nxt] <= need) {
                    pos = nxt;
                    got += count[nxt];
                    acc += total[nxt];
                }
            }
            best = Math.min(best, acc);
        }
        return nums[0] + best;
    }
}
