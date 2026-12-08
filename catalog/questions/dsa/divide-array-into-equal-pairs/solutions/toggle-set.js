/**
 * @param {number[]} nums
 * @return {boolean}
 */
function divideArray(nums) {
    const odd = new Set();
    for (const x of nums) {
        if (odd.has(x)) {
            odd.delete(x);
        } else {
            odd.add(x);
        }
    }
    return odd.size === 0;
}
