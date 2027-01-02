function countMultisets(n, k) {
    const MOD = 1000000007;
    // ways[kinds][room]: purchases of at most room items from the first kinds kinds, buying nothing included.
    const ways = Array.from({ length: n + 1 }, () => new Array(k + 1).fill(1));
    for (let kinds = 1; kinds <= n; kinds++) {
        for (let room = 1; room <= k; room++) {
            const above = ways[kinds - 1][room];
            const left = ways[kinds][room - 1];
            const found = (above + left) % MOD;
            ways[kinds][room] = found;
        }
    }
    const answer = (ways[n][k] - 1 + MOD) % MOD;
    return answer;
}
