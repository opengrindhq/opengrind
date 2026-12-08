class Solution {
    public int countSegmentSets(int n, int k) {
        final long MOD = 1000000007L;
        int top = n + k - 1;
        // row[j] = C(i, j) for the current i, built with Pascal's rule.
        long[] row = new long[top + 1];
        row[0] = 1;
        for (int i = 1; i <= top; i++) {
            for (int j = i; j >= 1; j--) row[j] = (row[j] + row[j - 1]) % MOD;
        }
        return (int) row[2 * k];
    }
}
