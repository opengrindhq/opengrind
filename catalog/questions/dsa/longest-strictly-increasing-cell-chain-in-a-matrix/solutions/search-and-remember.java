class Solution {
    private int rows, cols;
    private int[][] chain; // longest chain starting at each cell, 0 until it is worked out

    private int longestFrom(int[][] mat, int r, int c) {
        if (chain[r][c] != 0) return chain[r][c];
        List<int[]> jumps = new ArrayList<>();
        for (int other = 0; other < cols; other++) {
            if (mat[r][other] > mat[r][c]) jumps.add(new int[] {r, other});
        }
        for (int other = 0; other < rows; other++) {
            if (mat[other][c] > mat[r][c]) jumps.add(new int[] {other, c});
        }
        int bestNext = 0;
        for (int[] next : jumps) bestNext = Math.max(bestNext, longestFrom(mat, next[0], next[1]));
        int length = 1 + bestNext;
        chain[r][c] = length;
        return length;
    }

    public int maxIncreasingCells(int[][] mat) {
        rows = mat.length;
        cols = mat[0].length;
        chain = new int[rows][cols];
        int answer = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) answer = Math.max(answer, longestFrom(mat, r, c));
        }
        return answer;
    }
}
