/**
 * @param {number[]} nums
 * @return {number}
 */
function sumOfUnique(nums) {
    const counts = new Map();
    for (const value of nums) {
        const count = (counts.get(value) || 0) + 1;
        counts.set(value, count);
    }
    let total = 0;
    for (const [value, count] of counts) {
        if (count === 1) {
            total += value;
        }
    }
    return total;
}
