/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canSortArray(nums) {
    const countBits = (x) => {
        let count = 0;
        for (; x; x >>= 1) count += x & 1;
        return count;
    };
    const n = nums.length;
    const result = [];
    let i = 0;
    while (i < n) {
        const bits = countBits(nums[i]);
        let j = i;
        const run = [];
        while (j < n && countBits(nums[j]) === bits) {
            run.push(nums[j]);
            j++;
        }
        run.sort((a, b) => a - b);
        result.push(...run);
        i = j;
    }
    for (let k = 0; k + 1 < n; k++) {
        if (result[k] > result[k + 1]) return false;
    }
    return true;
}
