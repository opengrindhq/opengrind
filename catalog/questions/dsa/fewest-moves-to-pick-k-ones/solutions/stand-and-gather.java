class Solution {
    private static final long INF = Long.MAX_VALUE / 4;

    public long minMoves(int[] nums, int k, int maxChanges) {
        int n = nums.length;
        int q = 0;
        for (int x : nums) if (x == 1) q++;
        int[] ones = new int[q];
        int[] zeros = new int[n - q];
        int oi = 0, zi = 0;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) ones[oi++] = i;
            else zeros[zi++] = i;
        }
        long[] prefix = new long[q + 1];
        for (int i = 0; i < q; i++) prefix[i + 1] = prefix[i] + ones[i];
        long best = INF;
        for (int a = 0; a < n; a++) {
            int s = lowerBound(ones, a);
            boolean isOne = s < q && ones[s] == a;
            int r = upperBound(ones, a);
            long dn = INF;
            if (s > 0) dn = a - ones[s - 1];
            if (r < q) dn = Math.min(dn, ones[r] - a);
            int z = lowerBound(zeros, a);
            long dz = INF;
            if (z > 0) dz = a - zeros[z - 1];
            int z2 = upperBound(zeros, a);
            if (z2 < zeros.length) dz = Math.min(dz, zeros[z2] - a);
            if (q >= k) best = Math.min(best, nearestSum(ones, prefix, a, s, k));
            if (dz < INF) {
                best = Math.min(best, solve(ones, prefix, a, s, k, 1 + dz,
                        Math.max(0, k - maxChanges), Math.min(k, q)));
            }
            if (dn < dz) {
                int thr = isOne ? 2 : 1;
                best = Math.min(best, solve(ones, prefix, a, s, k, 1 + dn,
                        Math.max(thr, k - maxChanges), Math.min(k, q)));
            }
        }
        return best;
    }

    private static long nearestSum(int[] ones, long[] prefix, int a, int s, int t) {
        int q = ones.length;
        int lo = Math.max(0, t - (q - s)), hi = Math.min(t, s);
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a - ones[s - mid - 1] >= ones[s + t - mid - 1] - a) hi = mid;
            else lo = mid + 1;
        }
        int left = lo, right = t - left;
        return (long) a * left - (prefix[s] - prefix[s - left]) + (prefix[s + right] - prefix[s]) - (long) a * right;
    }

    private static long solve(int[] ones, long[] prefix, int a, int s, int k, long c, int jlo, int jhi) {
        if (jlo > jhi) return INF;
        int cnt = upperBound(ones, a + c) - lowerBound(ones, a - c);
        int t = Math.min(Math.max(cnt, jlo), jhi);
        return nearestSum(ones, prefix, a, s, t) + (long) (k - t) * c;
    }

    private static int lowerBound(int[] arr, long x) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    private static int upperBound(int[] arr, long x) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
