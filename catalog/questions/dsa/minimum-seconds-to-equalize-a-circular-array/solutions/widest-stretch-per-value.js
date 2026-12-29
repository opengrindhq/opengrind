/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumSeconds(nums) {
    const n = nums.length;
    const positions = new Map();
    nums.forEach((x, i) => {
        if (!positions.has(x)) positions.set(x, []);
        positions.get(x).push(i);
    });
    let best = Infinity;
    for (const where of positions.values()) {
        // The stretch across the join: from the last copy round to the first, whose slot counts as n further on.
        let left = where[where.length - 1];
        let right = where[0] + n;
        let gap = right - left;
        let widest = gap;
        // The stretches between neighbouring copies.
        for (let k = 1; k < where.length; k++) {
            left = where[k - 1];
            right = where[k];
            gap = right - left;
            widest = Math.max(widest, gap);
        }
        // The widest stretch fills from both ends, so its slowest slot waits half the steps, rounded down.
        const seconds = Math.floor(widest / 2);
        best = Math.min(best, seconds);
    }
    return best;
}
