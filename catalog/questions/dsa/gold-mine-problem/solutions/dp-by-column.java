class Solution {
    public int maxGold(int[][] mine) {
        int n = mine.length, m = mine[0].length;
        int[] best = new int[n];
        for (int r = 0; r < n; r++) best[r] = mine[r][0];
        for (int c = 1; c < m; c++) {
            int[] before = best;
            best = new int[n];
            for (int r = 0; r < n; r++) {
                int up = r - 1, down = r + 1;
                int largest = before[r];
                if (up >= 0) largest = Math.max(largest, before[up]);
                if (down < n) largest = Math.max(largest, before[down]);
                best[r] = largest + mine[r][c];
            }
        }
        int answer = 0;
        for (int v : best) answer = Math.max(answer, v);
        return answer;
    }
}
