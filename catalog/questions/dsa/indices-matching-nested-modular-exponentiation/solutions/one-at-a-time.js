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

// Multiply exp copies of base, one at a time, keeping only the remainder by mod.
function powMod(base, exp, mod) {
    let result = 1 % mod;
    for (let used = 0; used < exp; used++) {
        const product = result * base;
        result = product % mod;
    }
    return result;
}
