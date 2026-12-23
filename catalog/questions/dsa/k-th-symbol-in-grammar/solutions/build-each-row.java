class Solution {
    public int kthGrammar(int n, int k) {
        int[] row = {0};
        for (int made = 2; made <= n; made++) {
            int[] built = new int[row.length * 2];
            for (int i = 0; i < row.length; i++) {
                int symbol = row[i];
                built[2 * i] = symbol;          // the first of the pair is a copy
                built[2 * i + 1] = 1 - symbol;  // the second is the opposite
            }
            row = built;
        }
        return row[k - 1];
    }
}
