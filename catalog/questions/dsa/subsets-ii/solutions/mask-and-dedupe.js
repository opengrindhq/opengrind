/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function subsetsWithDup(nums) {
    // Two arrays with the same numbers are different objects, so each subset is kept under its text.
    const seen = new Map();
    for (let mask = 0; mask < 1 << nums.length; mask++) {
        // One bit for each position: 1 takes the value there, 0 leaves it.
        const bits = nums.map((_, i) => (mask >> i) & 1);
        // Sorted, so the same values picked from other positions give the same subset.
        const subset = nums.filter((_, i) => bits[i]).sort((a, b) => a - b);
        seen.set(subset.join(","), subset);
    }
    return [...seen.values()];
}
