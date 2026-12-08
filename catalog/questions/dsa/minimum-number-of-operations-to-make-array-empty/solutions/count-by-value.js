/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const count = new Map();
    for (const x of nums) count.set(x, (count.get(x) || 0) + 1);
    let total = 0;
    for (const c of count.values()) {
        if (c === 1) return -1;
        total += Math.floor((c + 2) / 3);
    }
    return total;
}
