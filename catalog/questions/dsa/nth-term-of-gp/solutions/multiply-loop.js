const MOD = 1000000007;

function nthTerm(n, a, r) {
    let value = a % MOD;
    for (let i = 0; i < n - 1; i++) {
        // At most about 10^11, so an ordinary number holds it exactly.
        value = value * r % MOD;
    }
    return value;
}
