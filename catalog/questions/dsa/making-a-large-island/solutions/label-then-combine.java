class Solution {
    public int largestIsland(int[][] grid) {
        int n = grid.length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int[][] label = new int[n][n];  // 0 means no island yet; islands are numbered from 1
        int[] sizes = new int[n * n + 1];  // sizes[k] is the size of island k
        int count = 0;
        for (int si = 0; si < n; si++) {
            for (int sj = 0; sj < n; sj++) {
                if (grid[si][sj] != 1 || label[si][sj] != 0) continue;
                int k = ++count;
                label[si][sj] = k;
                ArrayDeque<int[]> queue = new ArrayDeque<>();
                queue.add(new int[]{si, sj});
                while (!queue.isEmpty()) {
                    int[] cur = queue.poll();
                    sizes[k]++;
                    for (int d = 0; d < 4; d++) {
                        int ni = cur[0] + dr[d], nj = cur[1] + dc[d];
                        if (ni >= 0 && ni < n && nj >= 0 && nj < n && grid[ni][nj] == 1 && label[ni][nj] == 0) {
                            label[ni][nj] = k;
                            queue.add(new int[]{ni, nj});
                        }
                    }
                }
            }
        }
        int best = 0;
        for (int k = 1; k <= count; k++) best = Math.max(best, sizes[k]);  // the answer if nothing is flipped
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] != 0) continue;
                // Count each island once, even when several sides of this zero touch it.
                Set<Integer> seen = new HashSet<>();
                for (int d = 0; d < 4; d++) {
                    int ni = i + dr[d], nj = j + dc[d];
                    if (ni >= 0 && ni < n && nj >= 0 && nj < n && label[ni][nj] != 0) seen.add(label[ni][nj]);
                }
                int total = 1;
                for (int k : seen) total += sizes[k];
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
