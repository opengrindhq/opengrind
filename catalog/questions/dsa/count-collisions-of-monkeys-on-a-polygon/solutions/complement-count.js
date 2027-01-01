function monkeyMove(n) {
    // BigInt keeps the products exact; plain numbers lose precision above 2^53.
    const MOD = 1000000007n;
    let total = 1n, ways = 2n, blocks = n;
    while (blocks > 0) {
        if (blocks % 2 === 1) {
            const product = total * ways;
            total = product % MOD;
        }
        ways = ways * ways % MOD;
        blocks = Math.floor(blocks / 2);
    }
    return Number((total - 2n + MOD) % MOD);
}
