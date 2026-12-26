/**
 * @param {number[]} input
 * @return {boolean}
 */
function canSortArray(input) {
    const countBits = (x) => {
        let count = 0;
        for (; x; x >>= 1) count += x & 1;
        return count;
    };
    const nums = [...input];
    const n = nums.length;
    let changed = true;
    while (changed) {
        changed = false;
        for (let i = 0; i + 1 < n; i++) {
            const left = nums[i], right = nums[i + 1];
            const leftBits = countBits(left), rightBits = countBits(right);
            if (left > right && leftBits === rightBits) {
                nums[i] = right;
                nums[i + 1] = left;
                changed = true;
            }
        }
    }
    for (let i = 0; i + 1 < n; i++) {
        if (nums[i] > nums[i + 1]) return false;
    }
    return true;
}
