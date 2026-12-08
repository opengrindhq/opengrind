class Solution {
    public int subsequencesWithMiddleMode(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int[] uniq = new int[n];
        int d = 0;
        for (int i = 0; i < n; i++) {
            if (i == 0 || sorted[i] != sorted[i - 1]) uniq[d++] = sorted[i];
        }
        int[] a = new int[n];
        for (int i = 0; i < n; i++) a[i] = Arrays.binarySearch(uniq, 0, d, nums[i]);
        long[] total = new long[d];
        for (int v : a) total[v]++;
        long[] left = new long[d];
        long answer = 0;
        // Fix the middle pick at position j. Two picks come from the left, two from the right.
        for (int j = 0; j < n; j++) {
            int x = a[j];
            long lx = left[x];
            long rx = total[x] - lx - 1;
            long nl = j - lx;
            long nr = (n - 1 - j) - rx;
            // Sums over the other values: pairs of equal values on each side, and the sums that count
            // pairs of picks with two different values, which the one-copy case needs.
            long s2l = 0;
            long s2r = 0;
            long a1 = 0;
            long b1 = 0;
            for (int v = 0; v < d; v++) {
                if (v == x) continue;
                long lv = left[v];
                long rv = total[v] - lv;
                long pl = lv * (lv - 1) / 2;
                long pr = rv * (rv - 1) / 2;
                s2l += pl;
                s2r += pr;
                a1 += lv * ((nr - rv) * (nr - rv - 1) / 2 + pr);
                b1 += rv * ((nl - lv) * (nl - lv - 1) / 2 + pl);
            }
            long pairL = lx * (lx - 1) / 2;
            long pairR = rx * (rx - 1) / 2;
            long pick2L = nl * (nl - 1) / 2;
            long pick2R = nr * (nr - 1) / 2;
            long count = pairL * pairR;  // all four picks equal x
            count += pairL * rx * nr + lx * nl * pairR;  // three picks equal x
            count += pairL * pick2R + pick2L * pairR + lx * nl * rx * nr;  // two picks equal x
            count += lx * (a1 - s2r * nl) + rx * (b1 - s2l * nr);  // one pick equals x, the other three differ
            answer += count;
            left[x]++;
        }
        return (int) (answer % MOD);
    }
}
