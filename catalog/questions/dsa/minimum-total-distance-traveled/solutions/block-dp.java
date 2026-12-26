class Solution {
    public long minimumTotalDistance(int[] robot, int[][] factory) {
        int[] robots = robot.clone();
        int[][] sites = factory.clone();
        Arrays.sort(robots);
        Arrays.sort(sites, (a, b) -> Integer.compare(a[0], b[0]));
        int n = robots.length;
        long inf = Long.MAX_VALUE / 4; // room to add a real distance without overflow
        // best[i]: the least total distance to repair the first i robots with the factories seen so far.
        long[] best = new long[n + 1];
        Arrays.fill(best, inf);
        best[0] = 0;
        for (int[] site : sites) {
            long pos = site[0];
            int limit = site[1];
            long[] nxt = best.clone(); // this factory may take nobody
            for (int i = 1; i <= n; i++) {
                long walks = 0;
                for (int k = 1; k <= Math.min(limit, i); k++) {
                    int first = i - k;
                    long walk = Math.abs(robots[first] - pos);
                    walks += walk; // the last k of the first i robots, all walking here
                    long before = best[first];
                    long total = before + walks;
                    if (before < inf && total < nxt[i]) nxt[i] = total;
                }
            }
            best = nxt;
        }
        return best[n];
    }
}
