class Solution {
    public int minCost(int maxTime, int[][] edges, int[] passingFees) {
        final int unreached = -1;
        int n = passingFees.length;
        // best[t][c]: the least toll paid so far to stand in city c after exactly t minutes.
        int[][] best = new int[maxTime + 1][n];
        for (int[] row : best) Arrays.fill(row, unreached);
        List<List<int[]>> adj = new ArrayList<>();
        for (int c = 0; c < n; c++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[]{e[1], e[2]});
            adj.get(e[1]).add(new int[]{e[0], e[2]});
        }
        best[0][0] = passingFees[0];
        for (int now = 0; now <= maxTime; now++) {
            for (int city = 0; city < n; city++) {
                int paid = best[now][city];
                if (paid == unreached) continue;
                for (int[] step : adj.get(city)) {
                    int arrive = now + step[1];
                    if (arrive > maxTime) continue;
                    int toll = paid + passingFees[step[0]];
                    int slot = best[arrive][step[0]];
                    if (slot == unreached || toll < slot) best[arrive][step[0]] = toll;
                }
            }
        }
        int answer = -1;
        for (int t = 0; t <= maxTime; t++) {
            int here = best[t][n - 1];
            if (here != unreached && (answer == -1 || here < answer)) answer = here;
        }
        return answer;
    }
}
