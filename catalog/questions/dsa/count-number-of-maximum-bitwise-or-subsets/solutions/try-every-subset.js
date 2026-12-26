/**
 * @param {number[]} nums
 * @return {number}
 */
function countMaxOrSubsets(nums) {
    const n = nums.length;
    let best = 0;
    let count = 0;
    for (let mask = 1; mask < (1 << n); mask++) {
        let total = 0;
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) {
                total |= nums[i];
            }
        }
        if (total > best) {
            best = total;
            count = 1;
        } else if (total === best) {
            count += 1;
        }
    }
    return count;
}
