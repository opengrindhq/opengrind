/**
 * @param {number[]} nums
 * @return {boolean}
 */
function check(nums) {
    const n = nums.length;
    for (let shift = 0; shift < n; shift++) {
        const rotated = nums.slice(shift).concat(nums.slice(0, shift));
        let inOrder = true;
        for (let i = 0; i < n - 1; i++) {
            const value = rotated[i];
            const after = rotated[i + 1];
            if (value > after) {
                inOrder = false;
                break;
            }
        }
        if (inOrder) {
            return true;
        }
    }
    return false;
}
