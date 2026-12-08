function minimumPossibleSum(n, target) {
    const MOD = 1000000007n;
    const low = BigInt(Math.min(n, Math.floor(target / 2)));
    const high = BigInt(n) - low;
    const t = BigInt(target);
    const total = low * (low + 1n) / 2n + high * t + high * (high - 1n) / 2n;
    return Number(total % MOD);
}
