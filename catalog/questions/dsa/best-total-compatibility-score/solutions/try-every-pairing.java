class Solution {
    private int m, best;
    private int[][] score;
    private boolean[] free;

    public int maxCompatibilitySum(int[][] students, int[][] mentors) {
        m = students.length;
        score = new int[m][m];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < m; j++) {
                for (int q = 0; q < students[i].length; q++) {
                    if (students[i][q] == mentors[j][q]) {
                        score[i][j]++;
                    }
                }
            }
        }
        free = new boolean[m];
        Arrays.fill(free, true);
        best = -1;
        place(0, 0);
        return best;
    }

    private void place(int k, int total) {
        if (k == m) {
            int full = total;
            best = Math.max(best, full);
            return;
        }
        for (int j = 0; j < m; j++) {
            if (free[j]) {
                free[j] = false;
                int gain = score[k][j];
                place(k + 1, total + gain);
                free[j] = true;
            }
        }
    }
}
