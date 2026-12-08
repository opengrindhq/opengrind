class Solution {
    public int numMusicPlaylists(int n, int goal, int k) {
        final long MOD = 1_000_000_007L;
        // ways[i][j]: playlists of i plays that use exactly j different songs.
        long[][] ways = new long[goal + 1][n + 1];
        ways[0][0] = 1;
        for (int i = 1; i <= goal; i++) {
            for (int j = 1; j <= Math.min(i, n); j++) {
                long fresh = ways[i - 1][j - 1] * (n - j + 1) % MOD;
                long replay = ways[i - 1][j] * Math.max(j - k, 0) % MOD;
                ways[i][j] = (fresh + replay) % MOD;
            }
        }
        return (int) ways[goal][n];
    }
}
