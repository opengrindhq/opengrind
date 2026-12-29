class Solution {
    public int minimumMoves(int[][] grid) {
        List<int[]> spare = new ArrayList<>();  // one entry per extra stone, at the cell it sits in
        List<int[]> empty = new ArrayList<>();  // cells with no stone
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                for (int extra = 1; extra < grid[r][c]; extra++) spare.add(new int[]{r, c});
                if (grid[r][c] == 0) empty.add(new int[]{r, c});
            }
        }
        int k = empty.size();
        // best[mask]: fewest moves to fill exactly the empty cells in mask, using the first few spare stones.
        int[] best = new int[1 << k];
        Arrays.fill(best, Integer.MAX_VALUE);
        best[0] = 0;
        for (int mask = 0; mask < (1 << k); mask++) {
            if (best[mask] == Integer.MAX_VALUE) continue;
            int i = Integer.bitCount(mask);  // the next spare stone to place
            if (i >= spare.size()) continue;
            int sr = spare.get(i)[0], sc = spare.get(i)[1];
            for (int j = 0; j < k; j++) {
                if (((mask >> j) & 1) == 0) {
                    int er = empty.get(j)[0], ec = empty.get(j)[1];
                    int nxt = mask | (1 << j);
                    int moves = Math.abs(sr - er) + Math.abs(sc - ec);
                    int total = best[mask] + moves;
                    int held = best[nxt];
                    int kept = Math.min(held, total);
                    best[nxt] = kept;
                }
            }
        }
        return best[(1 << k) - 1];
    }
}
