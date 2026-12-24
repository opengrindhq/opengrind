/**
 * @param {number[]} nums
 * @return {number[]}
 */
function removeDuplicates(nums) {
    const kept = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        let copies = 0;
        for (let j = 0; j < i; j++) {
            if (nums[j] === x) {
                copies++;
            }
        }
        if (copies < 2) {
            kept.push(x);
        }
    }
    return kept;
}
