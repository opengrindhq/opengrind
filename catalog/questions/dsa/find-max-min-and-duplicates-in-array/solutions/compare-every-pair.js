/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function findMaxMinDuplicates(nums) {
    let greatest = nums[0], smallest = nums[0];
    const duplicates = [];
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        greatest = Math.max(greatest, value);
        smallest = Math.min(smallest, value);
        let found = false;
        for (let j = i + 1; j < nums.length; j++) {
            if (nums[j] === value) found = true;
        }
        if (found && !duplicates.includes(value)) duplicates.push(value);
    }
    duplicates.sort((a, b) => a - b);
    return [[greatest, smallest], duplicates];
}
