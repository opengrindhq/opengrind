class Solution {
    public long maxTaxiEarnings(int n, int[][] rides) {
        List<int[]>[] byEnd = new List[n + 1];
        for (int i = 0; i <= n; i++) {
            byEnd[i] = new ArrayList<>();
        }
        for (int[] ride : rides) {
            byEnd[ride[1]].add(new int[]{ride[0], ride[1] - ride[0] + ride[2]});
        }
        long[] best = new long[n + 1];
        for (int point = 1; point <= n; point++) {
            best[point] = best[point - 1];
            for (int[] item : byEnd[point]) {
                best[point] = Math.max(best[point], best[item[0]] + item[1]);
            }
        }
        return best[n];
    }
}
