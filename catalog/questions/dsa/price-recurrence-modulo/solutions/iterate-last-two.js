function priceOnDay(a, b, n) {
    const MOD = 1000000007n;
    let prev = BigInt(a), cur = BigInt(b);
    for (let i = 3; i <= n; i++) {
        const next = (prev + cur + prev * cur) % MOD;
        prev = cur;
        cur = next;
    }
    return Number(cur);
}
