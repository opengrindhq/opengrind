function sumOfPower(nums) {
    const MOD = 1000000007n;
    const values = [...nums].sort((a, b) => a - b).map(BigInt);
    let total = 0n;
    let running = 0n;  // the weakest strength of every group of the heroes so far, added up
    for (const v of values) {
        const square = v * v % MOD;
        const weakestSum = (running + v) % MOD;  // v joins each of those groups, or stands alone
        const added = square * weakestSum % MOD;
        total = (total + added) % MOD;
        running = (2n * running + v) % MOD;
    }
    return Number(total);
}
