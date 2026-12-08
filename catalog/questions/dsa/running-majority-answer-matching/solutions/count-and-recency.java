class Solution {
    public int[] instantScores(int[][] sheets) {
        int m = sheets.length;
        int n = sheets[0].length;
        int[][] counts = new int[n][5];
        int[][] last = new int[n][5];
        for (int q = 0; q < n; q++) Arrays.fill(last[q], -1);
        int[] best = new int[n];
        int[] result = new int[m];
        for (int p = 0; p < m; p++) {
            int[] row = sheets[p];
            for (int q = 0; q < n; q++) {
                int a = row[q];
                if (a == 0) continue;
                counts[q][a]++;
                last[q][a] = p;
                int top = 0;
                for (int o = 1; o <= 4; o++) {
                    if (counts[q][o] == 0) continue;
                    if (top == 0 || counts[q][o] > counts[q][top] || (counts[q][o] == counts[q][top] && last[q][o] > last[q][top])) top = o;
                }
                best[q] = top;
            }
            int score = 0;
            for (int q = 0; q < n; q++) {
                if (row[q] != 0 && row[q] == best[q]) score++;
            }
            result[p] = score;
        }
        return result;
    }
}
