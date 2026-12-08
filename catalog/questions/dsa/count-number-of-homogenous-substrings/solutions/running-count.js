/**
 * @param {string} s
 * @return {number}
 */
function countHomogenous(s) {
    const MOD = 1000000007;
    let total = 0, run = 0;  // run: how many uniform substrings end at the current letter
    for (let i = 0; i < s.length; i++) {
        run = i > 0 && s[i] === s[i - 1] ? run + 1 : 1;
        total = (total + run) % MOD;
    }
    return total;
}
