class Solution {
    public int snakesAndLadders(int[][] board) {
        int n = board.length;
        int target = n * n;
        int[] dist = new int[target + 1];
        Arrays.fill(dist, -1);
        dist[1] = 0;
        int[] order = new int[target];
        int head = 0;
        int tail = 0;
        order[tail++] = 1;
        while (head < tail) {
            int cur = order[head++];
            if (cur == target) return dist[cur];
            int rolls = dist[cur] + 1;
            int reach = Math.min(cur + 6, target);
            for (int nxt = cur + 1; nxt <= reach; nxt++) {
                int after = destination(board, n, nxt);  // at most one snake or ladder per roll
                if (dist[after] == -1) {
                    dist[after] = rolls;
                    order[tail++] = after;
                }
            }
        }
        return -1;
    }

    private int destination(int[][] board, int n, int square) {
        int row = (square - 1) / n;  // row counts up from the bottom
        int col = (square - 1) % n;
        if (row % 2 == 1) col = n - 1 - col;  // every second row runs right to left
        int fromTop = n - 1 - row;
        int value = board[fromTop][col];
        return value == -1 ? square : value;
    }
}
