/**
 * @param {string} s
 * @return {number}
 */
function minFlips(s) {
    const n = s.length;
    // The pattern has 0 at even positions of the doubled string. count is how many characters
    // in the window differ from it; the opposite pattern differs at all the others.
    let count = 0;
    let best = n;
    for (let k = 0; k < 2 * n; k++) {
        const start = Math.max(0, k - n + 1);
        const entering = s[k % n];
        const wanted = String(k % 2);
        if (entering !== wanted) count++;
        if (k >= n) {
            const leaving = s[start - 1];
            const leavingWanted = String((start - 1) % 2);
            if (leaving !== leavingWanted) count--;
        }
        if (k >= n - 1) {
            const other = n - count;
            best = Math.min(best, count, other);
        }
    }
    return best;
}
