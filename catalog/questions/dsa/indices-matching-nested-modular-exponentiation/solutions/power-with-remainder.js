/**
 * @param {number[][]} variables
 * @param {number} target
 * @return {number[]}
 */
function goodIndices(variables, target) {
    const answer = [];
    for (let i = 0; i < variables.length; i++) {
        const [a, b, c, m] = variables[i];
        const digit = powMod(a, b, 10);
        const value = powMod(digit, c, m);
        if (value === target) {
            answer.push(i);
        }
    }
    return answer;
}

// Multiply exp copies of base by pairing them up, keeping only remainders by mod.
function powMod(base, exp, mod) {
    let result = 1 % mod;
    base %= mod;
    while (exp > 0) {
        if (exp % 2 === 1) {  // an odd count leaves one copy without a partner
            const product = result * base;
            result = product % mod;
        }
        const square = base * base;  // one multiplication works out every pair
        base = square % mod;
        exp = Math.floor(exp / 2);
    }
    return result;
}
