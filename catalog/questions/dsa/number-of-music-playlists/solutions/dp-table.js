function numMusicPlaylists(n, goal, k) {
    const MOD = 1000000007;
    // ways[i][j]: playlists of i plays that use exactly j different songs.
    const ways = Array.from({ length: goal + 1 }, () => new Array(n + 1).fill(0));
    ways[0][0] = 1;
    for (let i = 1; i <= goal; i++) {
        for (let j = 1; j <= Math.min(i, n); j++) {
            const fresh = (ways[i - 1][j - 1] * (n - j + 1)) % MOD;
            const replay = (ways[i - 1][j] * Math.max(j - k, 0)) % MOD;
            ways[i][j] = (fresh + replay) % MOD;
        }
    }
    return ways[goal][n];
}
