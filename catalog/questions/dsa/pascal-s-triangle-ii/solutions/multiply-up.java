class Solution {
    public int[] getRow(int rowIndex) {
        int[] row = new int[rowIndex + 1];
        Arrays.fill(row, 1);
        for (int k = 1; k <= rowIndex; k++) {
            // The product can pass 32 bits, so it is taken as a long before the exact division.
            row[k] = (int) ((long) row[k - 1] * (rowIndex - k + 1) / k);
        }
        return row;
    }
}
