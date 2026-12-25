/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumMountainRemovals(nums) {
    const n = nums.length;
    const up = new Array(n).fill(1); // the longest strictly rising run that ends at each position
    for (let end = 0; end < n; end++) {
        for (let j = 0; j < end; j++) {
            if (nums[j] < nums[end]) up[end] = Math.max(up[end], up[j] + 1);
        }
    }
    const down = new Array(n).fill(1); // the longest strictly falling run that starts at each position
    for (let start = n - 1; start >= 0; start--) {
        for (let j = start + 1; j < n; j++) {
            if (nums[j] < nums[start]) down[start] = Math.max(down[start], down[j] + 1);
        }
    }
    const kept = new Array(n).fill(0); // the size of the largest mountain with its top at each position, 0 for none
    let bestKept = 0;
    for (let top = 1; top < n - 1; top++) {
        if (up[top] >= 2 && down[top] >= 2) {
            kept[top] = up[top] + down[top] - 1; // the top is counted on both sides
            bestKept = Math.max(bestKept, kept[top]);
        }
    }
    return n - bestKept;
}
