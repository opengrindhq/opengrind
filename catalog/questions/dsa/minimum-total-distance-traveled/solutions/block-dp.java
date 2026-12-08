class Solution {
    public long minimumTotalDistance(int[] robot, int[][] factory) {
        Arrays.sort(robot);
        Arrays.sort(factory, (a, b) -> Integer.compare(a[0], b[0]));
        int n = robot.length;
        long inf = Long.MAX_VALUE / 4;
        long[] best = new long[n + 1];
        Arrays.fill(best, inf);
        best[0] = 0;
        for (int[] site : factory) {
            long pos = site[0];
            int limit = site[1];
            long[] nxt = best.clone();
            for (int i = 1; i <= n; i++) {
                long cost = 0;
                for (int k = 1; k <= Math.min(limit, i); k++) {
                    cost += Math.abs(robot[i - k] - pos);
                    if (best[i - k] < inf) nxt[i] = Math.min(nxt[i], best[i - k] + cost);
                }
            }
            best = nxt;
        }
        return best[n];
    }
}
