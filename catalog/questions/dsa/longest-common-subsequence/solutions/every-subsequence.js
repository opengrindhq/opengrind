/**
 * @param {string} text1
 * @param {string} text2
 * @return {number}
 */
function longestCommonSubsequence(text1, text2) {
    // Walk big once, matching the letters of small in order.
    function isSubsequence(small, big) {
        let at = 0;
        for (const letter of big) {
            if (at < small.length && small[at] === letter) {
                at++;
            }
        }
        return at === small.length;
    }

    const m = text1.length;
    let best = 0;
    // Each bit of mask says whether that letter of text1 is kept.
    for (let mask = 0; mask < 2 ** m; mask++) {
        let kept = "";
        for (let i = 0; i < m; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                kept += text1[i];
            }
        }
        // Only a longer choice can beat best, so a shorter one is not checked.
        if (kept.length > best && isSubsequence(kept, text2)) {
            best = kept.length;
        }
    }
    return best;
}
