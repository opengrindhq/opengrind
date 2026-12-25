/**
 * @param {string} s
 * @return {number}
 */
function countHomogenous(s) {
    const MOD = 1000000007;
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        let j = i;
        while (j < s.length && s[j] === s[i]) {
            total += 1;
            j += 1;
        }
    }
    return total % MOD;
}
