class Solution {
    public int[] maxPoints(int[][] grid, int[] queries) {
        int rows = grid.length, cols = grid[0].length;
        Integer[] order = new Integer[queries.length];
        for (int i = 0; i < order.length; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(queries[a], queries[b]));
        int[] answer = new int[queries.length];
        boolean[][] seen = new boolean[rows][cols];
        PriorityQueue<int[]> edge = new PriorityQueue<>((x, y) -> Integer.compare(x[0], y[0]));
        seen[0][0] = true;
        edge.add(new int[]{grid[0][0], 0, 0});
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int collected = 0;
        for (int i : order) {
            while (!edge.isEmpty() && edge.peek()[0] < queries[i]) {
                int[] cell = edge.poll();
                int r = cell[1], c = cell[2];
                collected++;
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc]) {
                        seen[nr][nc] = true;
                        edge.add(new int[]{grid[nr][nc], nr, nc});
                    }
                }
            }
            answer[i] = collected;
        }
        return answer;
    }
}
