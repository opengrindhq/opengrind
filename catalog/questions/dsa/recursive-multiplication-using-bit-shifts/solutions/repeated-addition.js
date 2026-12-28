function multiplyMod(m, n) {
    const MOD = 1000000007;
    let total = 0;
    for (let used = 0; used < n; used++) {
        total = (total + m) % MOD;
    }
    return total;
}
