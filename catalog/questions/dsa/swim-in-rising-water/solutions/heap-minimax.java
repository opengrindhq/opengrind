import java.util.PriorityQueue;

class Solution {
    public int swimInWater(int[][] grid) {
        int n = grid.length;
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        boolean[][] done = new boolean[n][n];
        // Each entry is {time, row, column}, the smallest time first.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        heap.add(new int[] {grid[0][0], 0, 0});
        while (!heap.isEmpty()) {
            int[] entry = heap.poll();
            int time = entry[0], r = entry[1], c = entry[2];
            if (done[r][c]) {
                continue;
            }
            done[r][c] = true;
            if (r == n - 1 && c == n - 1) {
                return time;
            }
            for (int[] s : steps) {
                int nr = r + s[0], nc = c + s[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !done[nr][nc]) {
                    int height = grid[nr][nc];
                    int wait = Math.max(time, height); // the tallest cell so far decides, not the sum
                    heap.add(new int[] {wait, nr, nc});
                }
            }
        }
        return -1;
    }
}
