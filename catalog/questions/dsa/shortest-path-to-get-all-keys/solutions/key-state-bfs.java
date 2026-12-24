class Solution {
    public int shortestPathAllKeys(String[] grid) {
        int rows = grid.length, cols = grid[0].length();
        int startR = 0, startC = 0, keyCount = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                char ch = grid[r].charAt(c);
                if (ch == '@') {
                    startR = r;
                    startC = c;
                } else if (ch >= 'a' && ch <= 'z') {
                    keyCount++;
                }
            }
        }
        int everything = (1 << keyCount) - 1;
        // seen[r][c][held]: the cell was reached while holding exactly the keys in held, one bit each.
        boolean[][][] seen = new boolean[rows][cols][1 << keyCount];
        ArrayDeque<int[]> queue = new ArrayDeque<>();  // row, column, keys held, steps
        seen[startR][startC][0] = true;
        queue.add(new int[] {startR, startC, 0, 0});
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1], held = cur[2], steps = cur[3];
            int arrive = steps + 1;  // the steps to any cell next to this one
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                char ch = grid[nr].charAt(nc);
                if (ch == '#') continue;
                int now = held;
                if (ch >= 'a' && ch <= 'z') {
                    now |= 1 << (ch - 'a');
                } else if (ch >= 'A' && ch <= 'Z' && ((held >> (ch - 'A')) & 1) == 0) {
                    continue;
                }
                if (now == everything) return arrive;
                if (!seen[nr][nc][now]) {
                    seen[nr][nc][now] = true;
                    queue.add(new int[] {nr, nc, now, arrive});
                }
            }
        }
        return -1;
    }
}
