function countReachable(s, k) {
    // Two remainders multiplied together can pass what a plain number holds exactly, so these are BigInts.
    const MOD = 1000000007n;
    const windows = s.length - k + 1;
    let base = 2n, result = 1n, left = windows;
    while (left > 0) {
        if (left % 2 === 1) result = result * base % MOD;
        base = base * base % MOD;
        left = Math.floor(left / 2);
    }
    return Number(result);
}
