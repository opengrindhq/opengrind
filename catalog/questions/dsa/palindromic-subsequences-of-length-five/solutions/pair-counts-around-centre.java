class Solution {
    public int countPalindromes(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        // before[k][a][b]: pairs of positions i < j < k with digits a then b.
        long[][][] before = new long[n][10][10];
        long[] single = new long[10];
        long[][] pair = new long[10][10];
        for (int k = 0; k < n; k++) {
            int d = s.charAt(k) - '0';
            for (int a = 0; a < 10; a++) before[k][a] = pair[a].clone();
            for (int a = 0; a < 10; a++) pair[a][d] += single[a];
            single[d]++;
        }
        long total = 0;
        long[] singleRight = new long[10];
        long[][] pairRight = new long[10][10];
        for (int k = n - 1; k >= 0; k--) {
            for (int a = 0; a < 10; a++)
                for (int b = 0; b < 10; b++)
                    total = (total + before[k][a][b] * pairRight[b][a]) % MOD;
            int d = s.charAt(k) - '0';
            for (int a = 0; a < 10; a++) pairRight[d][a] += singleRight[a];
            singleRight[d]++;
        }
        return (int) total;
    }
}
