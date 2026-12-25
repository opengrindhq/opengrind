/**
 * @param {number[]} arr
 * @return {number}
 */
function minSubsetDifference(arr) {
    let total = 0;
    for (const x of arr) total += x;
    const can = new Array(total + 1).fill(false);  // can[s]: some group of the elements so far adds up to exactly s
    can[0] = true;
    for (const x of arr) {
        for (let s = total; s >= x; s--) {  // downward, so an element never builds on itself
            const rest = s - x;
            if (can[rest]) can[s] = true;
        }
    }
    let best = total;
    for (let lighter = 0; lighter <= Math.floor(total / 2); lighter++) {  // the smaller sum is never above half the total
        if (can[lighter]) {
            const other = total - lighter;
            const gap = other - lighter;
            best = Math.min(best, gap);
        }
    }
    return best;
}
