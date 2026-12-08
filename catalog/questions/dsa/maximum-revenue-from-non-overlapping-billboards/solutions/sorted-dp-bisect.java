class Solution {
    public long maxRevenue(int m, int[] billboards, int[] revenue, int x) {
        int n = billboards.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(billboards[a], billboards[b]));
        int[] pos = new int[n];
        long[] rev = new long[n];
        for (int i = 0; i < n; i++) {
            pos[i] = billboards[order[i]];
            rev[i] = revenue[order[i]];
        }
        long[] dp = new long[n + 1];
        for (int i = 0; i < n; i++) {
            int k = upperBound(pos, pos[i] - x);
            dp[i + 1] = Math.max(dp[i], rev[i] + dp[k]);
        }
        return dp[n];
    }

    private int upperBound(int[] a, int target) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
