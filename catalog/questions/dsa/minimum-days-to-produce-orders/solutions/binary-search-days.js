/**
 * @param {number[]} times
 * @param {number} orders
 * @return {number}
 */
function minDays(times, orders) {
    const minT = times.reduce((a, b) => Math.min(a, b), Infinity);
    let lo = 1, hi = minT * orders;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        let made = 0;
        for (const t of times) {
            made += Math.floor(mid / t);
            if (made >= orders) break;
        }
        if (made >= orders) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
