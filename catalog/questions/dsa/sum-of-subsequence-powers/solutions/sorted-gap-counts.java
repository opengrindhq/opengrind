class Solution {
    public int sumOfPowers(int[] nums, int k) {
        final long MOD = 1000000007L;
        long[] a = Arrays.stream(nums).asLongStream().sorted().toArray();
        int n = a.length;
        TreeSet<Long> gaps = new TreeSet<>();
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if (a[j] > a[i]) gaps.add(a[j] - a[i]);
        long total = 0, prevGap = 0;
        for (long t : gaps) {
            int[] lim = new int[n];
            for (int j = 0; j < n; j++) lim[j] = upperBound(a, a[j] - t) - 1;
            long[] ways = new long[n];
            Arrays.fill(ways, 1);
            for (int step = 0; step < k - 1; step++) {
                long[] pref = new long[n + 1];
                for (int i = 0; i < n; i++) pref[i + 1] = (pref[i] + ways[i]) % MOD;
                for (int j = 0; j < n; j++) ways[j] = lim[j] >= 0 ? pref[lim[j] + 1] : 0;
            }
            long count = 0;
            for (long w : ways) count = (count + w) % MOD;
            total = (total + ((t - prevGap) % MOD) * count) % MOD;
            prevGap = t;
        }
        return (int) total;
    }

    private int upperBound(long[] a, long value) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= value) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
