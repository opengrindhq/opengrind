function numMusicPlaylists(n, goal, k) {
    const MOD = 1000000007;
    // ways[i][j]: playlists of i plays that use exactly j different songs.
    const ways = Array.from({ length: goal + 1 }, () => new Array(n + 1).fill(0));
    ways[0][0] = 1;
    for (let i = 1; i <= goal; i++) {
        for (let j = 1; j <= Math.min(i, n); j++) {
            // The last play is a song's first play: j - 1 songs were used before it.
            const fewer = ways[i - 1][j - 1];
            const unused = n - (j - 1);
            const fresh = fewer * unused;
            // Or a replay: the same j songs were used, and the k latest are too recent.
            const same = ways[i - 1][j];
            const allowed = Math.max(j - k, 0);
            const replay = same * allowed;
            const total = (fresh + replay) % MOD;
            ways[i][j] = total;
        }
    }
    return ways[goal][n];
}
