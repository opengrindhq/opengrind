/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const n = nums.length;
    const values = new Set(nums);  // a repeat can't stay, so each value counts once
    let best = 0;
    // Try each value as the smallest one kept, and count every value inside the run that starts there.
    for (const low of values) {
        const high = low + n - 1;
        let kept = 0;
        for (const value of values) {
            if (low <= value && value <= high) kept++;
        }
        best = Math.max(best, kept);
    }
    return n - best;
}
