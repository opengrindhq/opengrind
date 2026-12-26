/**
 * @param {number[]} nums
 * @return {number}
 */
function subsetXORSum(nums) {
    const n = nums.length;
    let total = 0;
    for (let mask = 0; mask < 1 << n; mask++) {  // bit i of mask says whether nums[i] is chosen
        let chosenXor = 0;
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) {
                chosenXor ^= nums[i];
            }
        }
        total += chosenXor;
    }
    return total;
}
