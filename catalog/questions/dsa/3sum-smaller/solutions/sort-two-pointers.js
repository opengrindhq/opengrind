/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function countTriplets(nums, target) {
    nums = [...nums].sort((a, b) => a - b);
    const n = nums.length;
    let count = 0;
    for (let i = 0; i + 2 < n; i++) {
        let left = i + 1, right = n - 1;
        while (left < right) {
            const partners = right - left;  // every position after left, up to right
            const tripleSum = nums[i] + nums[left] + nums[right];
            if (tripleSum < target) {
                // Below the target with the largest partner, so below it with every partner.
                count += partners;
                left++;
            } else {
                right--;
            }
        }
    }
    return count;
}
