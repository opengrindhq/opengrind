class Solution {
    public int[] balancedRowSubset(int[][] grid) {
        int[] firstRow = new int[32];
        Arrays.fill(firstRow, -1);
        for (int i = 0; i < grid.length; i++) {
            int mask = 0;
            for (int j = 0; j < grid[i].length; j++)
                if (grid[i][j] == 1) mask |= 1 << j;
            if (mask == 0) return new int[] {i};
            if (firstRow[mask] < 0) firstRow[mask] = i;
        }
        for (int a = 1; a < 32; a++)
            for (int b = a + 1; b < 32; b++)
                if (firstRow[a] >= 0 && firstRow[b] >= 0 && (a & b) == 0)
                    return new int[] {Math.min(firstRow[a], firstRow[b]), Math.max(firstRow[a], firstRow[b])};
        return new int[0];
    }
}
