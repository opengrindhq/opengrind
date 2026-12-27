/**
 * @param {number[]} nums
 * @param {number} size
 * @param {number} top
 * @return {number[][]}
 */
function topInWindows(nums, size, top) {
    const result = [];
    for (let start = 0; start + size <= nums.length; start++) {
        const end = start + size - 1; // the window is start..end
        const window = nums.slice(start, end + 1);
        window.sort((a, b) => a - b); // smallest first, so read it from the back
        const largest = window.slice(size - top).reverse();
        result.push(largest);
    }
    return result;
}
