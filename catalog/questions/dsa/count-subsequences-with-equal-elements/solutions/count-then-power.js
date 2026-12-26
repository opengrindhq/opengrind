function countEqualSubsequences(arr) {
    const MOD = 1000000007;
    const counts = new Map();
    for (const x of arr) {
        counts.set(x, (counts.get(x) || 0) + 1);
    }
    let total = 0;
    for (const c of counts.values()) {
        let power = 1;
        for (let i = 0; i < c; i++) {
            power = (power * 2) % MOD;
        }
        const added = power - 1;
        total = (total + added) % MOD;
    }
    return total;
}
