/**
 * @param {string} s
 * @return {number}
 */
function numWays(s) {
    const MOD = 1000000007;
    const n = s.length;
    const onesIn = (from, to) => {
        let held = 0;
        for (let i = from; i < to; i++) {
            if (s[i] === '1') held++;
        }
        return held;
    };
    let count = 0;
    // cut1 is the position the first cut falls right after, and cut2 the same for the second cut.
    for (let cut1 = 0; cut1 < n - 2; cut1++) {
        const left = onesIn(0, cut1 + 1);
        const works = [];
        for (let cut2 = cut1 + 1; cut2 < n - 1; cut2++) {
            const middle = onesIn(cut1 + 1, cut2 + 1);
            const right = onesIn(cut2 + 1, n);
            if (middle === left && right === left) works.push(cut2);
        }
        count += works.length;
    }
    return count % MOD;
}
