function sumOfFlooredPairs(nums) {
    const MOD = 1000000007;
    let total = 0;
    for (const a of nums) {
        for (const b of nums) {
            const quotient = Math.floor(a / b);
            total += quotient;
        }
    }
    return total % MOD;
}
