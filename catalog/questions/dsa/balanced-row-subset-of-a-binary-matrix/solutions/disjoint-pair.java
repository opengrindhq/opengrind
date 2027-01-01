class Solution {
    public int[] balancedRowSubset(int[][] grid) {
        int[] firstRow = new int[32];
        Arrays.fill(firstRow, -1);
        List<Integer> masks = new ArrayList<>();
        for (int i = 0; i < grid.length; i++) {
            int mask = 0;
            for (int j = 0; j < grid[i].length; j++)
                if (grid[i][j] == 1) mask |= 1 << j;
            if (mask == 0) return new int[] {i};
            if (firstRow[mask] < 0) {
                firstRow[mask] = i;
                masks.add(mask);
            }
        }
        for (int x = 0; x < masks.size(); x++) {
            for (int y = x + 1; y < masks.size(); y++) {
                int upper = firstRow[masks.get(x)];
                int lower = firstRow[masks.get(y)];
                int shared = masks.get(x) & masks.get(y);
                if (shared == 0) return new int[] {upper, lower};
            }
        }
        return new int[0];
    }
}
