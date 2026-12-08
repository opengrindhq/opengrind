/**
 * @param {number[][]} variables
 * @param {number} target
 * @return {number[]}
 */
function goodIndices(variables, target) {
    const answer = [];
    for (let i = 0; i < variables.length; i++) {
        const [a, b, c, m] = variables[i];
        // The first power only matters modulo 10, so take the remainder straight away.
        const digit = powMod(a, b, 10);
        if (powMod(digit, c, m) === target) {
            answer.push(i);
        }
    }
    return answer;
}

// Base to the power exp, with the remainder after dividing by mod, by repeated squaring.
function powMod(base, exp, mod) {
    let result = 1 % mod;
    base %= mod;
    while (exp > 0) {
        if (exp % 2 === 1) {
            result = (result * base) % mod;
        }
        base = (base * base) % mod;
        exp = Math.floor(exp / 2);
    }
    return result;
}
