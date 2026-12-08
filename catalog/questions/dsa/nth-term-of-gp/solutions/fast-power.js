const MOD = 1000000007n;

function nthTerm(n, a, r) {
    let result = 1n;
    let base = BigInt(r) % MOD;
    let exponent = n - 1;
    while (exponent > 0) {
        if (exponent % 2 === 1) {
            result = result * base % MOD;
        }
        base = base * base % MOD;
        exponent = Math.floor(exponent / 2);
    }
    return Number(BigInt(a) % MOD * result % MOD);
}
