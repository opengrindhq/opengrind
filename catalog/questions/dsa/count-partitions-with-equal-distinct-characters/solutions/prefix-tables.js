function countPartitions(s) {
    const MOD = 1000000007;
    const n = s.length;
    // ways[d][i]: cuts of the first i characters where every piece has exactly d distinct characters.
    const ways = [];
    for (let d = 0; d <= 26; d++) ways.push(new Array(n + 1).fill(0));
    for (let d = 1; d <= 26; d++) ways[d][0] = 1;
    for (let i = 1; i <= n; i++) {
        const seen = new Array(26).fill(false);
        let distinct = 0;
        // Walk the start of the last piece leftwards, so its distinct count grows one step at a time.
        for (let j = i - 1; j >= 0; j--) {
            const c = s.charCodeAt(j) - 97;
            if (!seen[c]) {
                seen[c] = true;
                distinct++;
            }
            const before = ways[distinct][j];
            ways[distinct][i] = (ways[distinct][i] + before) % MOD;
        }
    }
    let total = 0;
    for (let d = 1; d <= 26; d++) total = (total + ways[d][n]) % MOD;
    return total;
}
