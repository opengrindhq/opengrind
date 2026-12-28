class Solution {
    public List<List<Integer>> rotateGrid(int[][] grid, int k) {
        int m = grid.length, n = grid[0].length;
        int[][] result = new int[m][];
        for (int r = 0; r < m; r++) result[r] = grid[r].clone();
        for (int layer = 0; layer < Math.min(m, n) / 2; layer++) {
            int top = layer, left = layer;
            int bottom = m - 1 - layer, right = n - 1 - layer;
            // The ring's cells in clockwise order, starting at the top-left corner.
            List<int[]> cells = new ArrayList<>();
            for (int c = left; c < right; c++) cells.add(new int[] {top, c});
            for (int r = top; r < bottom; r++) cells.add(new int[] {r, right});
            for (int c = right; c > left; c--) cells.add(new int[] {bottom, c});
            for (int r = bottom; r > top; r--) cells.add(new int[] {r, left});
            int size = cells.size();
            int[] values = new int[size];
            for (int i = 0; i < size; i++) values[i] = grid[cells.get(i)[0]][cells.get(i)[1]];
            int shift = k % size;
            for (int i = 0; i < size; i++) {
                // After k turns, the value `shift` places ahead has arrived at this cell.
                int source = (i + shift) % size;
                result[cells.get(i)[0]][cells.get(i)[1]] = values[source];
            }
        }
        List<List<Integer>> answer = new ArrayList<>();
        for (int[] row : result) {
            List<Integer> line = new ArrayList<>();
            for (int v : row) line.add(v);
            answer.add(line);
        }
        return answer;
    }
}
