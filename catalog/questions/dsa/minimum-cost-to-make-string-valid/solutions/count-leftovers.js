/**
 * @param {string} s
 * @return {number}
 */
function minCostToMakeValid(s) {
    if (s.length % 2 === 1) return -1;
    let openers = 0, closers = 0;
    for (const c of s) {
        if (c === '{') openers++;
        else if (openers > 0) openers--;
        else closers++;
    }
    const closerFlips = Math.floor((closers + 1) / 2);
    const openerFlips = Math.floor((openers + 1) / 2);
    return closerFlips + openerFlips;
}
