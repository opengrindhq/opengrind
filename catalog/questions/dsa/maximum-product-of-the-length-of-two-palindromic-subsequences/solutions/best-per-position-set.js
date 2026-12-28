/**
 * @param {string} s
 * @return {number}
 */
function maxProduct(s) {
    const n = s.length;
    const full = (1 << n) - 1;
    // best[mask]: the longest palindrome made only from the positions in mask.
    const best = new Array(1 << n).fill(0);
    for (let mask = 0; mask <= full; mask++) {
        let letters = "";
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) letters += s[i];
        }
        const backward = letters.split("").reverse().join("");
        const length = letters === backward ? letters.length : 0;
        best[mask] = length;
    }
    // Pass each value on to every larger set that contains it.
    for (let i = 0; i < n; i++) {
        const bit = 1 << i;
        for (let bigger = 0; bigger <= full; bigger++) {
            if (bigger & bit) {
                const smaller = bigger ^ bit;
                const longest = Math.max(best[bigger], best[smaller]);
                best[bigger] = longest;
            }
        }
    }
    // The second palindrome must avoid the first one's positions, so pair each set with what is left.
    let answer = 0;
    for (let first = 0; first <= full; first++) {
        const rest = full ^ first;
        const product = best[first] * best[rest];
        answer = Math.max(answer, product);
    }
    return answer;
}
