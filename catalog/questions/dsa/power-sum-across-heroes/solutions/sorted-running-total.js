function sumOfPower(nums) {
    const MOD = 1000000007n;
    const values = nums.map((x) => BigInt(x)).sort((a, b) => (a < b ? -1 : a > b ? 1 : 0));
    let total = 0n;
    let running = 0n;  // weaker heroes' strengths, weighted by 2 to the power of the gap
    for (const v of values) {
        total = (total + (v * v % MOD) * ((v + running) % MOD)) % MOD;
        running = (2n * running + v) % MOD;
    }
    return Number(total);
}
