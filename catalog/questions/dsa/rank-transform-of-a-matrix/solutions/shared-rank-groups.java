class Solution {
    private int[] parent;

    private int rootOf(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public int[][] matrixRankTransform(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        int[][] cells = new int[m * n][];
        int idx = 0;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                cells[idx++] = new int[] {matrix[r][c], r, c};
        Arrays.sort(cells, (a, b) -> Integer.compare(a[0], b[0]));

        // Nodes 0..m-1 are rows, m..m+n-1 are columns.
        parent = new int[m + n];
        for (int i = 0; i < m + n; i++) parent[i] = i;
        int[] lastRank = new int[m + n];
        int[][] answer = new int[m][n];

        int start = 0;
        while (start < cells.length) {
            int value = cells[start][0];
            int end = start;
            while (end < cells.length && cells[end][0] == value) end++;
            // Equal cells in one row or column must share a rank, so each cell joins its row to its column.
            for (int k = start; k < end; k++) {
                int r = cells[k][1], c = m + cells[k][2];
                parent[rootOf(r)] = rootOf(c);
            }
            // For each group, the largest rank used so far in any of its rows and columns.
            Map<Integer, Integer> best = new HashMap<>();
            for (int k = start; k < end; k++) {
                int r = cells[k][1], c = m + cells[k][2];
                int root = rootOf(r);
                best.put(root, Math.max(best.getOrDefault(root, 0), Math.max(lastRank[r], lastRank[c])));
            }
            for (int k = start; k < end; k++) {
                int r = cells[k][1], c = cells[k][2];
                int bar = best.get(rootOf(r));
                int newRank = bar + 1;
                answer[r][c] = newRank;
                lastRank[r] = newRank;
                lastRank[m + c] = newRank;
            }
            // Undo the joins: the next value makes its own.
            for (int k = start; k < end; k++) {
                parent[cells[k][1]] = cells[k][1];
                parent[m + cells[k][2]] = m + cells[k][2];
            }
            start = end;
        }
        return answer;
    }
}
