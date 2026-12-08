class Solution {
    public long[] countPairsByDistance(int n, int x, int y) {
        int a = Math.min(x, y), b = Math.max(x, y);
        long[] result = new long[n];
        if (a == b) {
            for (int k = 1; k <= n; k++) result[k - 1] = 2L * (n - k);
            return result;
        }
        int loop = b - a + 1, half = loop / 2;
        long[] around = new long[half + 1];
        for (int t = 1; t <= half; t++) around[t] = (2 * t < loop) ? 2 : 1;
        long[] count = new long[n + 4];
        for (int t = 1; t <= half; t++) count[t] += (2 * t < loop) ? loop : loop / 2;
        for (int size : new int[] {a - 1, n - b}) {
            for (int d = 1; d <= size; d++) count[d] += 1;
            long[] diff = new long[n + 4];
            for (int t = 1; t <= half; t++) {
                diff[t + 1] += around[t];
                diff[t + size + 1] -= around[t];
            }
            long run = 0;
            for (int k = 0; k < n + 4; k++) {
                run += diff[k];
                count[k] += run;
            }
            for (int t = 1; t < size; t++) count[t] += size - t;
        }
        int aHang = a - 1, bHang = n - b;
        long[] diff = new long[n + 4];
        for (int d1 = 1; d1 <= aHang; d1++) {
            diff[d1 + 2] += 1;
            diff[d1 + 2 + bHang] -= 1;
        }
        long run = 0;
        for (int k = 0; k < n + 4; k++) {
            run += diff[k];
            count[k] += run;
        }
        for (int k = 1; k <= n; k++) result[k - 1] = 2 * count[k];
        return result;
    }
}
