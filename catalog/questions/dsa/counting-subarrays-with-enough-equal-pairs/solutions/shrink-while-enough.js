/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countGood(nums, k) {
    const counts = new Map(); // how often each value appears in the window nums[left..right]
    let pairs = 0; // equal pairs inside the window
    let total = 0;
    let left = 0;
    for (let right = 0; right < nums.length; right++) {
        const value = nums[right];
        const copies = counts.get(value) || 0;
        pairs += copies; // the new value pairs with each copy already inside
        counts.set(value, copies + 1);
        let rest = pairs - (counts.get(nums[left]) - 1); // the pairs that stay if the leftmost number goes
        while (rest >= k) {
            pairs = rest;
            counts.set(nums[left], counts.get(nums[left]) - 1);
            left++;
            rest = pairs - (counts.get(nums[left]) - 1);
        }
        if (pairs >= k) {
            const works = left + 1; // every start from 0 up to left gives a good subarray
            total += works;
        }
    }
    return total;
}
