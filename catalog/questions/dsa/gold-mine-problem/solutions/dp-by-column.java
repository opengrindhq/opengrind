class Solution {
    public int maxGold(int[][] mine) {
        int n = mine.length, m = mine[0].length;
        int[] best = new int[n];
        for (int r = 0; r < n; r++) best[r] = mine[r][0];
        for (int c = 1; c < m; c++) {
            int[] next = new int[n];
            for (int r = 0; r < n; r++) {
                int prev = best[r];
                if (r > 0) prev = Math.max(prev, best[r - 1]);
                if (r + 1 < n) prev = Math.max(prev, best[r + 1]);
                next[r] = prev + mine[r][c];
            }
            best = next;
        }
        int answer = 0;
        for (int v : best) answer = Math.max(answer, v);
        return answer;
    }
}
