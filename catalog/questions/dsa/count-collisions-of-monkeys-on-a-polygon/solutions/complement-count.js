function monkeyMove(n) {
    // BigInt keeps the products exact; plain numbers lose precision above 2^53.
    const MOD = 1000000007n;
    let result = 1n, base = 2n, e = BigInt(n);
    while (e > 0n) {
        if (e & 1n) result = result * base % MOD;
        base = base * base % MOD;
        e >>= 1n;
    }
    return Number((result - 2n + MOD) % MOD);
}
