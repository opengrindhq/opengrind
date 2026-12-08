class Solution {
    public int tilingRectangle(int n, int m) {
        int[] height = new int[m];
        int[] best = {n * m + 1};
        search(n, m, height, 0, best);
        return best[0];
    }

    private void search(int n, int m, int[] height, int count, int[] best) {
        if (count >= best[0]) {
            return;
        }
        int x = 0;
        for (int c = 1; c < m; c++) {
            if (height[c] < height[x]) {
                x = c;
            }
        }
        int y = height[x];
        if (y == n) {
            best[0] = count;
            return;
        }
        int run = 0;
        while (x + run < m && height[x + run] == y) {
            run++;
        }
        for (int side = Math.min(run, n - y); side >= 1; side--) {
            for (int c = x; c < x + side; c++) height[c] += side;
            search(n, m, height, count + 1, best);
            for (int c = x; c < x + side; c++) height[c] -= side;
        }
    }
}
