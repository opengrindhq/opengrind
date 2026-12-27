class Solution {
    public int minMoves(int[][] grid, int[] depot, int[] customer, int battery, int vouchers) {
        int rows = grid.length, cols = grid[0].length;
        int B = battery + 1, V = vouchers + 1;
        int[] dist = new int[rows * cols * B * V];
        Arrays.fill(dist, Integer.MAX_VALUE);
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        int start = ((depot[0] * cols + depot[1]) * B + battery) * V + vouchers;
        dist[start] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int state = queue.pollFirst();
            int v = state % V;
            int rest = state / V;
            int b = rest % B;
            rest /= B;
            int c = rest % cols;
            int r = rest / cols;
            int d = dist[state];
            if (r == customer[0] && c == customer[1]) return d;
            if (v > 0 && b < battery) {
                int nxt = ((r * cols + c) * B + battery) * V + v - 1;
                if (dist[nxt] > d) {
                    dist[nxt] = d;
                    queue.addFirst(nxt);
                }
            }
            if (b == 0) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 1) continue;
                int nb = grid[nr][nc] == 2 ? battery : b - 1;
                int nxt = ((nr * cols + nc) * B + nb) * V + v;
                if (dist[nxt] > d + 1) {
                    dist[nxt] = d + 1;
                    queue.addLast(nxt);
                }
            }
        }
        return -1;
    }
}
