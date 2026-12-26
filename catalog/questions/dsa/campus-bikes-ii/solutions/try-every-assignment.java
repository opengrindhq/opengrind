class Solution {
    private int[][] workers, bikes;
    private int n, m, best;
    private boolean[] used;

    public int minTotalDistance(int[][] workers, int[][] bikes) {
        this.workers = workers;
        this.bikes = bikes;
        n = workers.length;
        m = bikes.length;
        used = new boolean[m];
        best = -1;
        place(0, 0);
        return best;
    }

    private void place(int k, int total) {
        if (k == n) {
            if (best < 0 || total < best) best = total;
            return;
        }
        int wx = workers[k][0], wy = workers[k][1];
        for (int j = 0; j < m; j++) {
            if (!used[j]) {
                used[j] = true;
                int distance = Math.abs(wx - bikes[j][0]) + Math.abs(wy - bikes[j][1]);
                int reached = total + distance;
                place(k + 1, reached);
                used[j] = false;
            }
        }
    }
}
