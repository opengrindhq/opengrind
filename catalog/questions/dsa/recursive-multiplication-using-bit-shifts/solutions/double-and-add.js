function multiplyMod(m, n) {
    const MOD = 1000000007;

    function go(a, b) {
        if (b === 0) return 0;
        const rest = go((a * 2) % MOD, b >> 1);
        return (b & 1) ? (rest + a) % MOD : rest;
    }

    return go(m % MOD, n);
}
