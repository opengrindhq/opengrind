class Solution {
    public int maxCompatibilitySum(int[][] students, int[][] mentors) {
        int m = students.length;
        int[][] score = new int[m][m];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < m; j++) {
                for (int k = 0; k < students[i].length; k++) {
                    if (students[i][k] == mentors[j][k]) {
                        score[i][j]++;
                    }
                }
            }
        }
        int[] best = new int[1 << m];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int taken = 0; taken < (1 << m); taken++) {
            if (best[taken] < 0) {
                continue;
            }
            int k = Integer.bitCount(taken);
            if (k == m) {
                continue;
            }
            for (int j = 0; j < m; j++) {
                if ((taken & (1 << j)) != 0) {
                    continue;
                }
                int nxt = taken | (1 << j);
                int gain = score[k][j];
                int total = best[taken] + gain;
                int kept = Math.max(best[nxt], total);
                best[nxt] = kept;
            }
        }
        return best[(1 << m) - 1];
    }
}
