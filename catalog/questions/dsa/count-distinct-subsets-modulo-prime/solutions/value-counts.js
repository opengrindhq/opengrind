function countDistinctSubsets(arr) {
    const MOD = 1000000007;
    const counts = new Map();
    for (const x of arr) counts.set(x, (counts.get(x) || 0) + 1);
    let ways = 1;
    for (const c of counts.values()) ways = (ways * (c + 1)) % MOD;
    return ways;
}
