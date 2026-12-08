class Solution {
    public List<String> winners(int[] xs, int[] ys) {
        boolean[][] win = new boolean[16][16];
        int[] dx = {-2, -2, 1, -1};
        int[] dy = {1, -1, -2, -2};
        for (int total = 2; total <= 30; total++) {
            for (int x = 1; x <= 15; x++) {
                int y = total - x;
                if (y < 1 || y > 15) continue;
                boolean w = false;
                for (int k = 0; k < 4; k++) {
                    int nx = x + dx[k], ny = y + dy[k];
                    if (nx >= 1 && nx <= 15 && ny >= 1 && ny <= 15 && !win[nx][ny]) w = true;
                }
                win[x][y] = w;
            }
        }
        List<String> out = new ArrayList<>();
        for (int i = 0; i < xs.length; i++) out.add(win[xs[i]][ys[i]] ? "First" : "Second");
        return out;
    }
}
