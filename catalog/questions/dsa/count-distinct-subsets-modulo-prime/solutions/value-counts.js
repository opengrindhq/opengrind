function countDistinctSubsets(arr) {
    const MOD = 1000000007;
    const counts = new Map();
    for (const x of arr) counts.set(x, (counts.get(x) || 0) + 1);
    let ways = 1;
    for (const c of counts.values()) {
        const options = c + 1;
        ways = (ways * options) % MOD;
    }
    return ways;
}
