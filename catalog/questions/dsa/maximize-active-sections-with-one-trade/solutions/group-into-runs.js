/**
 * @param {string} s
 * @return {number}
 */
function maxActiveSectionsAfterTrade(s) {
    const runs = [];
    let ones = 0;
    for (let i = 0; i < s.length;) {
        let j = i;
        while (j < s.length && s[j] === s[i]) j++;
        runs.push([s[i], j - i]);
        if (s[i] === '1') ones += j - i;
        i = j;
    }
    let best = 0;
    for (let k = 1; k + 1 < runs.length; k++) {
        if (runs[k][0] === '1') {
            const left = runs[k - 1][1];
            const right = runs[k + 1][1];
            const gain = left + right;
            best = Math.max(best, gain);
        }
    }
    return ones + best;
}
