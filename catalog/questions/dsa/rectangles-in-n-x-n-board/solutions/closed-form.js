const MOD = 1000000007n;

function countNonSquareRectangles(n) {
    const N = BigInt(n);
    const pairs = N * (N + 1n) / 2n;
    const total = (pairs * pairs) % MOD;
    const squares = (N * (N + 1n) * (2n * N + 1n) / 6n) % MOD;
    return Number((total - squares + MOD) % MOD);
}
