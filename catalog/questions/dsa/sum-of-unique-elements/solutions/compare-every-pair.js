/**
 * @param {number[]} nums
 * @return {number}
 */
function sumOfUnique(nums) {
    let total = 0;
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        let repeated = false;
        for (let j = 0; j < nums.length; j++) {
            if (j !== i && nums[j] === value) {
                repeated = true; // one other copy is enough
                break;
            }
        }
        if (!repeated) {
            total += value;
        }
    }
    return total;
}
