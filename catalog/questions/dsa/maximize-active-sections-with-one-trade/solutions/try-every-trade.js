/**
 * @param {string} s
 * @return {number}
 */
function maxActiveSectionsAfterTrade(s) {
    const n = s.length;
    const countOnes = (cells) => {
        let count = 0;
        for (const c of cells) if (c === '1') count++;
        return count;
    };
    let best = countOnes(s);
    for (let start = 0, end; start < n; start = end) {
        end = start;
        while (end < n && s[end] === s[start]) end++;
        // Only a run of 1s with a 0 on both sides can be turned off.
        if (s[start] === '0' || start === 0 || end === n) continue;
        const on = s.split('');
        on.fill('0', start, end);
        // The longest run of 0s is the best one to fill.
        let gapStart = 0, gapEnd = 0;
        for (let i = 0, j; i < n; i = j) {
            j = i;
            while (j < n && on[j] === on[i]) j++;
            if (on[i] === '0' && j - i > gapEnd - gapStart) {
                gapStart = i;
                gapEnd = j;
            }
        }
        on.fill('1', gapStart, gapEnd);
        best = Math.max(best, countOnes(on));
    }
    return best;
}
