function modPow(x, n, m) {
    const mod = BigInt(m);
    let result = 1n % mod;
    let base = BigInt(x) % mod;
    while (n > 0) {
        if (n & 1) result = result * base % mod;
        base = base * base % mod;
        n >>= 1;
    }
    return Number(result);
}
