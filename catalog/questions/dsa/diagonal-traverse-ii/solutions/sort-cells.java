class Solution {
    public int[] findDiagonalOrder(int[][] nums) {
        List<int[]> cells = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            for (int j = 0; j < nums[i].length; j++) {
                int value = nums[i][j];
                cells.add(new int[] {i + j, -i, value});
            }
        }
        cells.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] out = new int[cells.size()];
        int p = 0;
        for (int[] cell : cells) {
            int value = cell[2];
            out[p++] = value;
        }
        return out;
    }
}
