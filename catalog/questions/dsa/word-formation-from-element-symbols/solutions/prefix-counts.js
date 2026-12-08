function countFormations(word, symbols) {
    const MOD = 1000000007;
    const allowed = new Set(symbols);
    let longest = 0;
    for (const s of symbols) longest = Math.max(longest, s.length);
    const n = word.length;
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1;
    for (let end = 1; end <= n; end++) {
        for (let len = 1; len <= Math.min(longest, end); len++) {
            if (allowed.has(word.substring(end - len, end))) {
                ways[end] = (ways[end] + ways[end - len]) % MOD;
            }
        }
    }
    return ways[n];
}
