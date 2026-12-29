class Solution {
    public int maxOnesMatrix(int width, int height, int n, int limit) {
        // The first extraRows rows of an n by n tile fit in the grid once more than its other rows. Columns work the same way.
        int tilesDown = height / n, extraRows = height % n;
        int moreDown = tilesDown + 1;
        int tilesAcross = width / n, extraCols = width % n;
        int moreAcross = tilesAcross + 1;
        // Each group: how many copies its places have in the grid, and how many places of the tile it holds.
        int[][] groups = {
            {moreDown * moreAcross, extraRows * extraCols},
            {moreDown * tilesAcross, extraRows * (n - extraCols)},
            {tilesDown * moreAcross, (n - extraRows) * extraCols},
            {tilesDown * tilesAcross, (n - extraRows) * (n - extraCols)}
        };
        Arrays.sort(groups, (x, y) -> y[0] - x[0]);
        int total = 0, left = limit;
        for (int[] group : groups) {
            int copies = group[0], count = group[1];
            int take = Math.min(count, left);
            int gain = take * copies;
            total += gain;
            left -= take;
        }
        return total;
    }
}
