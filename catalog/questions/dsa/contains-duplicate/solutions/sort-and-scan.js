/**
 * @param {number[]} nums
 * @return {boolean}
 */
function containsDuplicate(nums) {
    const ordered = [...nums].sort((a, b) => a - b); // a sorted copy: equal values end up side by side
    for (let i = 1; i < ordered.length; i++) {
        const before = ordered[i - 1];
        const value = ordered[i];
        if (value === before) {
            return true;
        }
    }
    return false;
}
