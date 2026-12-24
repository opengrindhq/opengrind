/**
 * @param {number[]} nums
 * @return {number}
 */
function findMaxOnes(nums) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        let zeros = 0;
        for (let end = start; end < nums.length; end++) {
            if (nums[end] === 0) {
                zeros++;
                if (zeros > 1) break;
            }
            const length = end - start + 1;
            best = Math.max(best, length);
        }
    }
    return best;
}
