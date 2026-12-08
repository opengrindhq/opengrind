class Solution {
    public int[] zigzagTraversal(int[][] grid) {
        List<Integer> walk = new ArrayList<>();
        for (int r = 0; r < grid.length; r++) {
            if (r % 2 == 0) {
                for (int c = 0; c < grid[r].length; c++) {
                    walk.add(grid[r][c]);
                }
            } else {
                for (int c = grid[r].length - 1; c >= 0; c--) {
                    walk.add(grid[r][c]);
                }
            }
        }
        int[] kept = new int[(walk.size() + 1) / 2];
        for (int i = 0; i < walk.size(); i += 2) {
            kept[i / 2] = walk.get(i);
        }
        return kept;
    }
}
