class Solution {
    public int countPalindromes(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        // before[k][a][b]: pairs of positions i < j < k holding digit a, then digit b.
        long[][][] before = new long[n][10][10];
        long[] single = new long[10];
        long[][] pair = new long[10][10];
        for (int i = 0; i < n; i++) {
            int d = s.charAt(i) - '0';
            for (int a = 0; a < 10; a++) before[i][a] = pair[a].clone();
            // Every earlier a makes one new pair with this d.
            for (int a = 0; a < 10; a++) pair[a][d] += single[a];
            single[d]++;
        }
        long total = 0;
        long[] singleRight = new long[10];
        // pairRight[b][a]: pairs of positions after the middle k holding digit b, then digit a.
        long[][] pairRight = new long[10][10];
        for (int k = n - 1; k >= 0; k--) {
            long[][] left = before[k];
            // The left side reads a then b, so the right side must read b then a.
            long here = 0;
            for (int a = 0; a < 10; a++)
                for (int b = 0; b < 10; b++)
                    here += left[a][b] * pairRight[b][a];
            total = (total + here) % MOD;
            // The middle moves left, so its digit c now stands before every digit on the right.
            int c = s.charAt(k) - '0';
            for (int a = 0; a < 10; a++) pairRight[c][a] += singleRight[a];
            singleRight[c]++;
        }
        return (int) total;
    }
}
