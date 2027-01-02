/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function beautifulSubstrings(s, k) {
    // The smallest number whose square is a multiple of k. v * v is a multiple of k exactly when v is a multiple of it.
    let root = 1;
    while ((root * root) % k !== 0) root++;
    const n = s.length;
    // One number holds the balance and the remainder. Adding n keeps the balance from going below zero.
    const seen = new Map([[n * root, 1]]);
    let vowels = 0, balance = 0, count = 0;
    for (const ch of s) {
        if ("aeiou".includes(ch)) {
            vowels++;
            balance++;
        } else {
            balance--;
        }
        const remainder = vowels % root;
        const key = (balance + n) * root + remainder;
        const found = seen.get(key) || 0;
        count += found;
        seen.set(key, found + 1);
    }
    return count;
}
