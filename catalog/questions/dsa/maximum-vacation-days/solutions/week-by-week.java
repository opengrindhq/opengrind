class Solution {
    public int maxVacationDays(int[][] flights, int[][] days) {
        int n = days.length, k = days[0].length;
        int unreachable = -1;
        int[] total = new int[n];
        Arrays.fill(total, unreachable);
        total[0] = 0;
        for (int week = 0; week < k; week++) {
            int[] now = new int[n];
            Arrays.fill(now, unreachable);
            for (int here = 0; here < n; here++) {
                if (total[here] == unreachable) continue;
                for (int there = 0; there < n; there++) {
                    if (there == here || flights[here][there] == 1) {
                        now[there] = Math.max(now[there], total[here] + days[there][week]);
                    }
                }
            }
            total = now;
        }
        int best = 0;
        for (int value : total) best = Math.max(best, value);
        return best;
    }
}
