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
        let chars = "";
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) chars += s[i];
        }
        if (chars === chars.split("").reverse().join("")) best[mask] = chars.length;
    }
    // Pass each value on to every larger set that contains it.
    for (let i = 0; i < n; i++) {
        const bit = 1 << i;
        for (let mask = 0; mask <= full; mask++) {
            if (mask & bit) best[mask] = Math.max(best[mask], best[mask ^ bit]);
        }
    }
    let answer = 0;
    for (let mask = 0; mask <= full; mask++) {
        answer = Math.max(answer, best[mask] * best[full ^ mask]);
    }
    return answer;
}
