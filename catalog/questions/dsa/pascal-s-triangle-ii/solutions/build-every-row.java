class Solution {
    public int[] getRow(int rowIndex) {
        int[][] rows = new int[rowIndex + 1][];
        rows[0] = new int[] {1};
        for (int i = 1; i <= rowIndex; i++) {
            int[] above = rows[i - 1];
            int[] row = new int[i + 1];
            rows[i] = row;
            row[0] = 1;
            for (int j = 1; j < i; j++) {
                int left = above[j - 1];
                int right = above[j];
                int entry = left + right;
                row[j] = entry;
            }
            row[i] = 1;
        }
        return rows[rowIndex];
    }
}
