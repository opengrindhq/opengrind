/**
 * @param {number[]} times
 * @param {number} orders
 * @return {number}
 */
function minDays(times, orders) {
    const minT = times.reduce((a, b) => Math.min(a, b), Infinity);
    // The fastest machine alone fills the order by day hi, so the answer is no later.
    let lo = 1, hi = minT * orders;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        let made = 0;
        for (let i = 0; i < times.length; i++) {
            made += Math.floor(mid / times[i]);  // whole items machine i has finished by day mid
            if (made >= orders) break;           // already enough, so the other machines needn't be counted
        }
        if (made >= orders) hi = mid;  // every later day is enough too; mid may still be the first
        else lo = mid + 1;             // every earlier day is too early as well
    }
    return lo;
}
