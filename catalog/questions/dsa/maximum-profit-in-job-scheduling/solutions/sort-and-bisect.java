class Solution {
    public int jobScheduling(int[] startTime, int[] endTime, int[] profit) {
        int n = startTime.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(endTime[a], endTime[b]));
        int[] ends = new int[n];
        for (int i = 0; i < n; i++) ends[i] = endTime[order[i]];

        int[] best = new int[n + 1];  // best[i]: most profit from the first i jobs in end order
        for (int i = 1; i <= n; i++) {
            int start = startTime[order[i - 1]], gain = profit[order[i - 1]];
            // k: how many of the earlier jobs end by this job's start
            int lo = 0, hi = i - 1;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (ends[mid] <= start) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            int k = lo;
            int take = best[k] + gain;
            int skip = best[i - 1];
            best[i] = Math.max(take, skip);
        }
        return best[n];
    }
}
