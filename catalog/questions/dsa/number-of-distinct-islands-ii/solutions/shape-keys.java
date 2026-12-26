class Solution {
    public int countDistinctIslands(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        boolean[][] seen = new boolean[m][n];
        Set<String> shapes = new HashSet<>();
        int[] di = {1, -1, 0, 0};
        int[] dj = {0, 0, 1, -1};
        for (int si = 0; si < m; si++) {
            for (int sj = 0; sj < n; sj++) {
                if (grid[si][sj] != 1 || seen[si][sj]) continue;
                seen[si][sj] = true;
                List<int[]> cells = new ArrayList<>();
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[]{si, sj});
                while (!stack.isEmpty()) {
                    int[] cur = stack.pop();
                    cells.add(cur);
                    for (int d = 0; d < 4; d++) {
                        int ni = cur[0] + di[d], nj = cur[1] + dj[d];
                        if (ni >= 0 && ni < m && nj >= 0 && nj < n && grid[ni][nj] == 1 && !seen[ni][nj]) {
                            seen[ni][nj] = true;
                            stack.push(new int[]{ni, nj});
                        }
                    }
                }
                String name = shapeKey(cells);
                shapes.add(name);
            }
        }
        return shapes.size();
    }

    // The smallest key of the eight copies. Each copy is slid so its smallest row and column are 0.
    private String shapeKey(List<int[]> cells) {
        String best = null;
        for (int swap = 0; swap < 2; swap++) {
            for (int sx = -1; sx <= 1; sx += 2) {
                for (int sy = -1; sy <= 1; sy += 2) {
                    int size = cells.size();
                    int[][] moved = new int[size][2];
                    int loX = Integer.MAX_VALUE, loY = Integer.MAX_VALUE;
                    for (int k = 0; k < size; k++) {
                        int x = cells.get(k)[0], y = cells.get(k)[1];
                        int a = swap == 1 ? y * sx : x * sx;
                        int b = swap == 1 ? x * sy : y * sy;
                        moved[k][0] = a;
                        moved[k][1] = b;
                        loX = Math.min(loX, a);
                        loY = Math.min(loY, b);
                    }
                    List<String> parts = new ArrayList<>();
                    for (int k = 0; k < size; k++) {
                        parts.add((moved[k][0] - loX) + "," + (moved[k][1] - loY));
                    }
                    Collections.sort(parts);
                    String key = String.join(";", parts);
                    if (best == null || key.compareTo(best) < 0) best = key;
                }
            }
        }
        return best;
    }
}
