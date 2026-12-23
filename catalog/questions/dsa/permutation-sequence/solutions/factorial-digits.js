/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getPermutation(n, k) {
    const fact = [1];
    const digits = []; // digits not used yet, in order
    for (let i = 1; i <= n; i++) {
        fact.push(fact[i - 1] * i);
        digits.push(i);
    }
    let skip = k - 1; // arrangements that come before the answer
    const out = [];
    for (let size = n; size >= 1; size--) {
        const block = fact[size - 1]; // arrangements behind each choice of digit
        const index = Math.floor(skip / block); // whole blocks to pass
        skip %= block;
        const digit = digits.splice(index, 1)[0];
        out.push(digit);
    }
    return out.join("");
}
