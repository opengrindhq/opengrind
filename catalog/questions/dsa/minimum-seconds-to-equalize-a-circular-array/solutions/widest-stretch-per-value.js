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
        let widest = where[0] + n - where[where.length - 1];
        for (let k = 1; k < where.length; k++) {
            widest = Math.max(widest, where[k] - where[k - 1]);
        }
        best = Math.min(best, Math.floor(widest / 2));
    }
    return best;
}
