function countBinaryStrings(n) {
    const MOD = 1000000007;
    let endZero = 1, endOne = 1;
    for (let i = 1; i < n; i++) {
        const nextZero = (endZero + endOne) % MOD;
        endOne = endZero;
        endZero = nextZero;
    }
    return (endZero + endOne) % MOD;
}
