class Solution {
    public int numMusicPlaylists(int n, int goal, int k) {
        final long MOD = 1_000_000_007L;
        // ways[i][j]: playlists of i plays that use exactly j different songs.
        long[][] ways = new long[goal + 1][n + 1];
        ways[0][0] = 1;
        for (int i = 1; i <= goal; i++) {
            for (int j = 1; j <= Math.min(i, n); j++) {
                // The last play is a song's first play: j - 1 songs were used before it.
                long fewer = ways[i - 1][j - 1];
                int unused = n - (j - 1);
                long fresh = fewer * unused;
                // Or a replay: the same j songs were used, and the k latest are too recent.
                long same = ways[i - 1][j];
                int allowed = Math.max(j - k, 0);
                long replay = same * allowed;
                long total = (fresh + replay) % MOD;
                ways[i][j] = total;
            }
        }
        return (int) ways[goal][n];
    }
}
