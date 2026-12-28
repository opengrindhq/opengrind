function countFormations(word, symbols) {
    const MOD = 1000000007;
    const allowed = new Set(symbols);
    let longest = 0;
    for (const s of symbols) longest = Math.max(longest, s.length);
    const n = word.length;
    // ways[k]: in how many ways the first k letters can be built
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1; // one way to build nothing
    for (let end = 1; end <= n; end++) {
        for (let length = 1; length <= Math.min(longest, end); length++) {
            const start = end - length;
            const piece = word.substring(start, end);
            if (allowed.has(piece)) {
                ways[end] = (ways[end] + ways[start]) % MOD;
            }
        }
    }
    return ways[n];
}
