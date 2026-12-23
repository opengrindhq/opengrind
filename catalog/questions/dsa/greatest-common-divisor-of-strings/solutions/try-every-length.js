/**
 * @param {string} str1
 * @param {string} str2
 * @return {string}
 */
function gcdOfStrings(str1, str2) {
    const n = str1.length, m = str2.length;
    for (let k = Math.min(n, m); k > 0; k--) {
        const piece = str1.slice(0, k);
        const over1 = n % k, over2 = m % k;
        if (over1 === 0 && over2 === 0) {
            if (piece.repeat(n / k) === str1 && piece.repeat(m / k) === str2) {
                return piece;
            }
        }
    }
    return "";
}
