class Solution {
    public int minPushBox(char[][] grid) {
        int rows = grid.length, cols = grid[0].length, cells = rows * cols;
        boolean[] open = new boolean[cells];
        int start = 0, box = 0, target = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                int i = r * cols + c;
                char ch = grid[r][c];
                open[i] = ch != '#';
                if (ch == 'S') start = i;
                else if (ch == 'B') box = i;
                else if (ch == 'T') target = i;
            }
        int[] dr = {-1, 1, 0, 0}, dc = {0, 0, -1, 1};
        int[][] beside = new int[cells][4];
        for (int i = 0; i < cells; i++)
            for (int k = 0; k < 4; k++) {
                int r = i / cols + dr[k], c = i % cols + dc[k];
                beside[i][k] = (r >= 0 && r < rows && c >= 0 && c < cols) ? r * cols + c : -1;
            }
        boolean[] seen = new boolean[cells * cells];
        List<Integer> level = new ArrayList<>();
        level.add(box * cells + start);
        int pushes = 0;
        while (!level.isEmpty()) {
            List<Integer> upcoming = new ArrayList<>();
            for (int i = 0; i < level.size(); i++) {
                int s = level.get(i);
                if (seen[s]) continue;
                seen[s] = true;
                int b = s / cells, p = s % cells;
                if (b == target) return pushes;
                for (int k = 0; k < 4; k++) {
                    int q = beside[p][k];
                    if (q < 0 || !open[q]) continue;
                    if (q != b) {
                        level.add(b * cells + q);
                    } else {
                        int nb = beside[b][k];
                        if (nb >= 0 && open[nb]) upcoming.add(nb * cells + b);
                    }
                }
            }
            level = upcoming;
            pushes++;
        }
        return -1;
    }
}
