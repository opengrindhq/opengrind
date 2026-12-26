/**
 * @param {string} s
 * @return {number}
 */
function maxScore(s) {
    const n = s.length;
    let totalOnes = 0;
    for (const ch of s) {
        if (ch === "1") totalOnes++;
    }
    let zerosLeft = 0;
    let onesRight = totalOnes; // before the first cut, every character is on the right
    let best = 0;
    for (let cut = 1; cut < n; cut++) { // stops while the right part still holds a character
        const c = s[cut - 1]; // the character the cut passes: it moves from the right part to the left
        if (c === "0") zerosLeft++;
        else onesRight--;
        const score = zerosLeft + onesRight;
        best = Math.max(best, score);
    }
    return best;
}
