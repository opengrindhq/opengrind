/**
 * @param {string} s
 * @return {number}
 */
function maxScore(s) {
    const n = s.length;
    let best = 0;
    for (let cut = 1; cut < n; cut++) { // the left part is the first `cut` characters
        let zerosLeft = 0;
        let onesRight = 0;
        for (let i = 0; i < n; i++) {
            if (i < cut && s[i] === "0") zerosLeft++;
            else if (i >= cut && s[i] === "1") onesRight++;
        }
        const score = zerosLeft + onesRight;
        best = Math.max(best, score);
    }
    return best;
}
