function sumFrom(first, count) {
    // first, first + 1, ...: count copies of first, plus the extras 0, 1, ..., count - 1.
    return count * first + count * (count - 1n) / 2n;
}

function minimumPossibleSum(n, target) {
    const MOD = 1000000007n;
    const low = BigInt(Math.min(n, Math.floor(target / 2)));  // how many of 1, 2, 3, ... we take
    const high = BigInt(n) - low;  // how many of target, target + 1, ... we take
    const lowSum = sumFrom(1n, low);
    const highSum = sumFrom(BigInt(target), high);
    const total = lowSum + highSum;
    return Number(total % MOD);
}
