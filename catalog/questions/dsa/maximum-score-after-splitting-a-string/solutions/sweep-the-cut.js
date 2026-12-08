/**
 * @param {string} s
 * @return {number}
 */
function maxScore(s) {
    let onesRight = 0;
    for (const c of s) {
        if (c === "1") onesRight++;
    }
    let zerosLeft = 0, best = 0;
    for (let k = 0; k + 1 < s.length; k++) {
        if (s[k] === "0") zerosLeft++;
        else onesRight--;
        best = Math.max(best, zerosLeft + onesRight);
    }
    return best;
}
