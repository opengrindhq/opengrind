class Solution {
    public int minimumMoves(int[][] grid) {
        List<int[]> spare = new ArrayList<>();
        List<int[]> empty = new ArrayList<>();
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                for (int extra = 1; extra < grid[r][c]; extra++) spare.add(new int[]{r, c});
                if (grid[r][c] == 0) empty.add(new int[]{r, c});
            }
        }
        int k = empty.size();
        int[] best = new int[1 << k];
        Arrays.fill(best, Integer.MAX_VALUE);
        best[0] = 0;
        for (int mask = 0; mask < (1 << k); mask++) {
            if (best[mask] == Integer.MAX_VALUE) continue;
            int placed = Integer.bitCount(mask);
            if (placed >= spare.size()) continue;
            int[] s = spare.get(placed);
            for (int j = 0; j < k; j++) {
                if ((mask & (1 << j)) != 0) continue;
                int[] e = empty.get(j);
                int cost = best[mask] + Math.abs(s[0] - e[0]) + Math.abs(s[1] - e[1]);
                int next = mask | (1 << j);
                if (cost < best[next]) best[next] = cost;
            }
        }
        return best[(1 << k) - 1];
    }
}
