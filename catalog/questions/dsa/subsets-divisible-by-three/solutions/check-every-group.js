/**
 * @param {number[]} nums
 * @return {number}
 */
function countGroups(nums) {
    const n = nums.length;
    let total = 0;
    for (let first = 0; first < n - 1; first++) {
        for (let second = first + 1; second < n; second++) {
            const pairSum = nums[first] + nums[second];
            let found = pairSum % 3 === 0 ? 1 : 0;  // the pair on its own
            for (let third = second + 1; third < n; third++) {
                if ((pairSum + nums[third]) % 3 === 0) found++;
            }
            total += found;
        }
    }
    return total;
}
