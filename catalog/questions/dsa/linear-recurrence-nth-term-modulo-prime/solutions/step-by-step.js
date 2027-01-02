/**
 * @param {number} n
 * @return {number}
 */
function nthTerm(n) {
    const MOD = 1000000007;
    let older = 1, newer = 1;
    for (let position = 2; position <= n; position++) {
        const value = (2 * newer + 3 * older) % MOD;
        older = newer;
        newer = value;
    }
    return newer;
}
