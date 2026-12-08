/**
 * @param {number} n
 * @return {number}
 */
function nthTerm(n) {
    const MOD = 1000000007n;
    const mul = (x, y) => [
        [(x[0][0] * y[0][0] + x[0][1] * y[1][0]) % MOD, (x[0][0] * y[0][1] + x[0][1] * y[1][1]) % MOD],
        [(x[1][0] * y[0][0] + x[1][1] * y[1][0]) % MOD, (x[1][0] * y[0][1] + x[1][1] * y[1][1]) % MOD]
    ];
    let result = [[1n, 0n], [0n, 1n]];
    let base = [[2n, 3n], [1n, 0n]];
    let e = n - 1;
    while (e > 0) {
        if (e % 2 === 1) result = mul(result, base);
        base = mul(base, base);
        e = Math.floor(e / 2);
    }
    return Number((result[0][0] + result[0][1]) % MOD);
}
