/**
 * @param {number} n
 * @param {number[]} batteries
 * @return {number}
 */
function maxRunTime(n, batteries) {
    let total = 0;
    for (const b of batteries) total += b;
    let lo = 0, hi = Math.floor(total / n);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        let usable = 0;
        for (const b of batteries) usable += Math.min(b, mid);
        if (usable >= n * mid) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
