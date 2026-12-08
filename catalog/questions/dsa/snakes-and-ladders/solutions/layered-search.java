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
            for (int nxt = cur + 1; nxt <= Math.min(cur + 6, target); nxt++) {
                int after = destination(board, n, nxt);
                if (dist[after] == -1) {
                    dist[after] = dist[cur] + 1;
                    order[tail++] = after;
                }
            }
        }
        return -1;
    }

    private int destination(int[][] board, int n, int square) {
        int row = (square - 1) / n;
        int col = (square - 1) % n;
        if (row % 2 == 1) col = n - 1 - col;
        int value = board[n - 1 - row][col];
        return value == -1 ? square : value;
    }
}
