class Solution {
    public List<Long> countBlackBlocks(int m, int n, int[][] coordinates) {
        // Each black cell is kept as a single number, row * n + column.
        Set<Long> black = new HashSet<>();
        for (int[] cell : coordinates) black.add((long) cell[0] * n + cell[1]);
        long[] arr = new long[5];
        for (long x = 0; x < m - 1; x++) {
            for (long y = 0; y < n - 1; y++) {
                int count = 0;
                if (black.contains(x * n + y)) count++;
                if (black.contains((x + 1) * n + y)) count++;
                if (black.contains(x * n + y + 1)) count++;
                if (black.contains((x + 1) * n + y + 1)) count++;
                arr[count]++;
            }
        }
        List<Long> res = new ArrayList<>();
        for (long v : arr) res.add(v);
        return res;
    }
}
