function countReachable(s, k) {
    const MOD = 1000000007n;
    let exponent = s.length - k + 1;
    let result = 1n, base = 2n;
    while (exponent > 0) {
        if (exponent & 1) result = result * base % MOD;
        base = base * base % MOD;
        exponent >>= 1;
    }
    return Number(result);
}
