function countNonCrossingMatchings(n) {
    const MOD = 1000000007n;
    const m = n / 2;
    const ways = new Array(m + 1).fill(0n);
    ways[0] = 1n; // no points: one way, tie nothing
    for (let pairs = 1; pairs <= m; pairs++) {
        let total = 0n;
        for (let k = 0; k < pairs; k++) {
            const inside = k; // ropes between point 0 and its partner, 2k + 1
            const outside = pairs - 1 - k; // ropes on the other side
            const product = ways[inside] * ways[outside];
            total = (total + product) % MOD;
        }
        ways[pairs] = total;
    }
    return Number(ways[m]);
}
