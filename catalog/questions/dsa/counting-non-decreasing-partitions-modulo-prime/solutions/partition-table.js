function countPartitions(n, k) {
    const MOD = 1000000007;
    // table[total][groups]: ways to split total into that many groups, sizes never decreasing
    const table = Array.from({length: n + 1}, () => new Array(k + 1).fill(0));
    table[0][0] = 1;
    for (let total = 1; total <= n; total++) {
        for (let groups = 1; groups <= Math.min(total, k); groups++) {
            const startsWithOne = table[total - 1][groups - 1];  // drop the group of 1
            const allBigger = table[total - groups][groups];  // take 1 from every group
            const ways = (startsWithOne + allBigger) % MOD;
            table[total][groups] = ways;
        }
    }
    return table[n][k];
}
