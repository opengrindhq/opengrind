class Solution {
    public int containVirus(int[][] isInfected) {
        int rows = isInfected.length, cols = isInfected[0].length;
        int[][] grid = new int[rows][];
        for (int r = 0; r < rows; r++) {
            grid[r] = isInfected[r].clone();
        }
        int[] dy = {1, -1, 0, 0};
        int[] dx = {0, 0, 1, -1};
        int total = 0;
        while (true) {
            boolean[][] seen = new boolean[rows][cols];
            List<List<int[]>> cellsOf = new ArrayList<>();
            List<Set<Integer>> threatenedOf = new ArrayList<>();
            List<Integer> wallsOf = new ArrayList<>();
            for (int r = 0; r < rows; r++) {
                for (int c = 0; c < cols; c++) {
                    if (grid[r][c] == 1 && !seen[r][c]) {
                        List<int[]> cells = new ArrayList<>();
                        Set<Integer> threatened = new HashSet<>();
                        int walls = 0;
                        Deque<int[]> stack = new ArrayDeque<>();
                        stack.push(new int[] {r, c});
                        seen[r][c] = true;
                        while (!stack.isEmpty()) {
                            int[] cur = stack.pop();
                            cells.add(cur);
                            for (int d = 0; d < 4; d++) {
                                int ny = cur[0] + dy[d], nx = cur[1] + dx[d];
                                if (ny < 0 || ny >= rows || nx < 0 || nx >= cols) {
                                    continue;
                                }
                                if (grid[ny][nx] == 0) {
                                    threatened.add(ny * cols + nx);
                                    walls++;
                                } else if (grid[ny][nx] == 1 && !seen[ny][nx]) {
                                    seen[ny][nx] = true;
                                    stack.push(new int[] {ny, nx});
                                }
                            }
                        }
                        cellsOf.add(cells);
                        threatenedOf.add(threatened);
                        wallsOf.add(walls);
                    }
                }
            }
            int best = -1;
            for (int i = 0; i < threatenedOf.size(); i++) {
                if (!threatenedOf.get(i).isEmpty()
                        && (best < 0 || threatenedOf.get(i).size() > threatenedOf.get(best).size())) {
                    best = i;
                }
            }
            if (best < 0) {
                return total;
            }
            int needed = wallsOf.get(best);
            total += needed;
            for (int[] cell : cellsOf.get(best)) {
                grid[cell[0]][cell[1]] = 2;
            }
            for (int i = 0; i < threatenedOf.size(); i++) {
                if (i != best) {
                    for (int code : threatenedOf.get(i)) {
                        grid[code / cols][code % cols] = 1;
                    }
                }
            }
        }
    }
}
