class Solution {
    public List<Long> countBlackBlocks(int m, int n, int[][] coordinates) {
        // Key is the block's top-left cell as a single number; value is how many black cells it holds.
        Map<Long, Integer> touched = new HashMap<>();
        for (int[] cell : coordinates) {
            int x = cell[0], y = cell[1];
            for (int cx = x - 1; cx <= x; cx++) {
                for (int cy = y - 1; cy <= y; cy++) {
                    if (cx >= 0 && cx < m - 1 && cy >= 0 && cy < n - 1) {
                        touched.merge((long) cx * n + cy, 1, Integer::sum);
                    }
                }
            }
        }
        long[] arr = new long[5];
        for (int count : touched.values()) arr[count]++;
        arr[0] = (long) (m - 1) * (n - 1) - arr[1] - arr[2] - arr[3] - arr[4];
        List<Long> res = new ArrayList<>();
        for (long v : arr) res.add(v);
        return res;
    }
}
