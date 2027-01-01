/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countGood(nums, k) {
    let total = 0;
    for (let right = 0; right < nums.length; right++) {
        const counts = new Map(); // how often each value appears in nums[left..right]
        let pairs = 0; // equal pairs in nums[left..right]
        let found = 0;
        for (let left = right; left >= 0; left--) {
            const copies = counts.get(nums[left]) || 0;
            pairs += copies; // this number pairs with each copy already inside
            counts.set(nums[left], copies + 1);
            if (pairs >= k) found++;
        }
        total += found;
    }
    return total;
}
