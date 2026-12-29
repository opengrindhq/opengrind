/**
 * @param {string} s
 * @return {number}
 */
function numberOfWays(s) {
    let zerosTotal = 0;
    for (const c of s) {
        if (c === '0') zerosTotal++;
    }
    const onesTotal = s.length - zerosTotal;
    let zerosSeen = 0, onesSeen = 0, ways = 0;
    for (const ch of s) {
        let before, after;
        if (ch === '1') {
            // A middle one needs a zero on each side.
            before = zerosSeen;
            after = zerosTotal - zerosSeen;
            onesSeen++;
        } else {
            // A middle zero needs a one on each side.
            before = onesSeen;
            after = onesTotal - onesSeen;
            zerosSeen++;
        }
        const picks = before * after;
        ways += picks;
    }
    return ways;
}
