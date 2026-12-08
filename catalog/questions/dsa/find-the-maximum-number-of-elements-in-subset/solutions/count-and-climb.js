/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumLength(nums) {
    const count = new Map();
    for (const v of nums) count.set(v, (count.get(v) || 0) + 1);
    let best = 0;
    if (count.has(1)) {
        const ones = count.get(1);
        best = ones % 2 === 1 ? ones : ones - 1;
    }
    for (const base of count.keys()) {
        if (base === 1) continue;
        let length = 0;
        let top = base;
        while ((count.get(top) || 0) >= 2) {
            length += 2;
            top = top * top;
        }
        length += (count.get(top) || 0) === 1 ? 1 : -1;
        best = Math.max(best, length);
    }
    return best;
}
