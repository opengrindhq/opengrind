/**
 * @param {number[]} nums
 * @return {number}
 */
function mostFrequentEven(nums) {
    const counts = new Map();
    for (const x of nums) {
        const remainder = x % 2;
        if (remainder === 0) {
            const count = (counts.get(x) || 0) + 1;
            counts.set(x, count);
        }
    }
    if (counts.size === 0) {
        return -1;
    }
    let bestVal = -1;
    let bestCount = -1;
    for (const [val, count] of counts) {
        if (count > bestCount || (count === bestCount && val < bestVal)) {
            bestCount = count;
            bestVal = val;
        }
    }
    return bestVal;
}
