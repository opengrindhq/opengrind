class Solution {
    public int[] getRow(int rowIndex) {
        int[] row = new int[rowIndex + 1];
        Arrays.fill(row, 1);
        for (int k = 1; k <= rowIndex; k++) {
            int before = row[k - 1];
            int choices = rowIndex - k + 1;
            // The product can pass 32 bits, so it is taken as a long before the exact division.
            long product = (long) before * choices;
            int entry = (int) (product / k);
            row[k] = entry;
        }
        return row;
    }
}
