/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function longestEqualSubarray(nums, k) {
    const spots = new Map();
    nums.forEach((value, i) => {
        if (!spots.has(value)) spots.set(value, []);
        spots.get(value).push(i);
    });
    let best = 0;
    for (const at of spots.values()) {
        let left = 0;
        for (let right = 0; right < at.length; right++) {
            // The other values between the window's ends are the deletions it needs.
            while ((at[right] - at[left] + 1) - (right - left + 1) > k) {
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
    }
    return best;
}
