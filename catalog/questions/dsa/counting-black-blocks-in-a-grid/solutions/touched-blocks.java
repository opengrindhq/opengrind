class Solution {
    public List<Long> countBlackBlocks(int m, int n, int[][] coordinates) {
        long rows = m - 1, cols = n - 1;  // a block's top-left corner fits in this many rows and columns
        // Key is the block's top-left cell as a single number; value is how many black cells it holds.
        Map<Long, Integer> touched = new HashMap<>();
        for (int[] cell : coordinates) {
            int x = cell[0], y = cell[1];
            for (int cx = x - 1; cx <= x; cx++) {
                for (int cy = y - 1; cy <= y; cy++) {
                    if (cx >= 0 && cx < rows && cy >= 0 && cy < cols) {
                        long key = (long) cx * n + cy;
                        int tally = touched.getOrDefault(key, 0) + 1;
                        touched.put(key, tally);
                    }
                }
            }
        }
        long[] arr = new long[5];
        for (int count : touched.values()) arr[count]++;
        long withBlack = 0;  // blocks that hold at least one black cell
        for (int held = 1; held <= 4; held++) withBlack += arr[held];
        arr[0] = rows * cols - withBlack;
        List<Long> res = new ArrayList<>();
        for (long v : arr) res.add(v);
        return res;
    }
}
