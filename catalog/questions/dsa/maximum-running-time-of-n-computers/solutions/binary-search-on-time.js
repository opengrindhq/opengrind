/**
 * @param {number} n
 * @param {number[]} batteries
 * @return {number}
 */
function maxRunTime(n, batteries) {
    let total = 0;
    for (const charge of batteries) total += charge;
    // Even with no charge wasted, the total shared by n computers lasts no longer than high.
    let low = 0, high = Math.floor(total / n);
    while (low < high) {
        const mid = Math.floor((low + high + 1) / 2); // rounded up, so that low = mid always moves
        // In a run of mid minutes a battery can serve for at most mid of them.
        let usable = 0;
        for (const charge of batteries) usable += Math.min(charge, mid);
        const needed = n * mid;
        if (usable >= needed) {
            low = mid; // mid works, so every shorter run does too; mid may still be the longest
        } else {
            high = mid - 1; // mid is too long, so every longer run is too
        }
    }
    return low;
}
