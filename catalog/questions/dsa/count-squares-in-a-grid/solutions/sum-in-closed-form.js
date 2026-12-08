function countSquares(sizes) {
    const MOD = 1000000007n;
    return sizes.map(([n, m]) => {
        const a = BigInt(n);
        const b = BigInt(m);
        const s = a < b ? a : b;
        const ones = s * (s - 1n) / 2n;
        const squares = (s - 1n) * s * (2n * s - 1n) / 6n;
        const total = s * a * b - (a + b) * ones + squares;
        return Number(total % MOD);
    });
}
