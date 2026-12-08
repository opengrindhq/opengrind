function countNonCrossingMatchings(n) {
    const MOD = 1000000007n;
    const m = n / 2;
    const ways = new Array(m + 1).fill(0n);
    ways[0] = 1n;
    for (let pairs = 1; pairs <= m; pairs++) {
        let total = 0n;
        for (let k = 0; k < pairs; k++) {
            total = (total + ways[k] * ways[pairs - 1 - k]) % MOD;
        }
        ways[pairs] = total;
    }
    return Number(ways[m]);
}
