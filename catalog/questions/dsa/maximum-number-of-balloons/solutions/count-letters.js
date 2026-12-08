/**
 * @param {string} text
 * @return {number}
 */
function maxNumberOfBalloons(text) {
    const idx = (c) => c.charCodeAt(0) - 97;
    const cnt = new Array(26).fill(0);
    for (const ch of text) {
        cnt[idx(ch)]++;
    }
    // One copy needs one b, a and n, and two l and two o. The letter that runs out first sets the limit.
    return Math.min(
        cnt[idx("b")],
        cnt[idx("a")],
        cnt[idx("n")],
        Math.floor(cnt[idx("l")] / 2),
        Math.floor(cnt[idx("o")] / 2)
    );
}
