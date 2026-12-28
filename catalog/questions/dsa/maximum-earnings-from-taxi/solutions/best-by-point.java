class Solution {
    public long maxTaxiEarnings(int n, int[][] rides) {
        // byEnd[p] holds {pickup point, profit} for every ride that gets off at point p.
        List<int[]>[] byEnd = new List[n + 1];
        for (int i = 0; i <= n; i++) {
            byEnd[i] = new ArrayList<>();
        }
        for (int[] ride : rides) {
            byEnd[ride[1]].add(new int[]{ride[0], ride[1] - ride[0] + ride[2]});
        }
        long[] best = new long[n + 1]; // best[p]: the most money by point p; best[0] is a spare 0
        for (int point = 1; point <= n; point++) {
            long kept = best[point - 1]; // nobody gets off here
            best[point] = kept;
            for (int[] item : byEnd[point]) {
                int start = item[0], profit = item[1];
                long total = best[start] + profit; // this ride is the last one
                best[point] = Math.max(best[point], total);
            }
        }
        return best[n];
    }
}
