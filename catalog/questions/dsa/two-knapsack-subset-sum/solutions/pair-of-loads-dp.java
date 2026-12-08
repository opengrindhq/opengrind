class Solution {
    public int maxPackedWeight(int[] arr, int w1, int w2) {
        boolean[][] reach = new boolean[w1 + 1][w2 + 1];
        reach[0][0] = true;
        for (int x : arr) {
            for (int a = w1; a >= 0; a--) {
                for (int b = w2; b >= 0; b--) {
                    if ((a >= x && reach[a - x][b]) || (b >= x && reach[a][b - x])) {
                        reach[a][b] = true;
                    }
                }
            }
        }
        int best = 0;
        for (int a = 0; a <= w1; a++) {
            for (int b = 0; b <= w2; b++) {
                if (reach[a][b]) best = Math.max(best, a + b);
            }
        }
        return best;
    }
}
