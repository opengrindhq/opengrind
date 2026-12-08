/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getPermutation(n, k) {
    const fact = [1];
    for (let i = 1; i <= n; i++) {
        fact[i] = fact[i - 1] * i;
    }
    const digits = [];
    for (let i = 1; i <= n; i++) {
        digits.push(i);
    }
    let out = "";
    k--;
    for (let size = n; size >= 1; size--) {
        const index = Math.floor(k / fact[size - 1]);
        k %= fact[size - 1];
        out += digits.splice(index, 1)[0];
    }
    return out;
}
