/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function beautifulSubstrings(s, k) {
    // The smallest r with r * r a multiple of k: a vowel count is a multiple of k's root exactly when its square is.
    let root = 1;
    while ((root * root) % k !== 0) root++;
    const n = s.length;
    const keyOf = (balance, vowels) => (balance + n) * root + (vowels % root);
    const seen = new Map([[keyOf(0, 0), 1]]);
    let vowels = 0, balance = 0, total = 0;
    for (const ch of s) {
        if ("aeiou".includes(ch)) {
            vowels++;
            balance++;
        } else {
            balance--;
        }
        const key = keyOf(balance, vowels);
        const before = seen.get(key) || 0;
        total += before;
        seen.set(key, before + 1);
    }
    return total;
}
