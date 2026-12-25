/**
 * @param {string} s
 * @return {number}
 */
function countHomogenous(s) {
    const MOD = 1000000007;
    let total = 0, ending = 0;  // ending: how many uniform substrings end at the current letter
    for (let i = 0; i < s.length; i++) {
        ending = i > 0 && s[i] === s[i - 1] ? ending + 1 : 1;
        total = (total + ending) % MOD;
    }
    return total;
}
