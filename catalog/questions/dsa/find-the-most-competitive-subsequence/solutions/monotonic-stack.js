/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function mostCompetitive(nums, k) {
    const picks = [];
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        const value = nums[i];
        const rest = n - i; // values still to read, this one included
        while (picks.length > 0 && picks[picks.length - 1] > value) {
            const below = picks.length - 1;
            const longest = below + rest; // the longest list we could still build without the top pick
            if (longest < k) {
                break;
            }
            picks.pop();
        }
        if (picks.length < k) {
            picks.push(value);
        }
    }
    return picks;
}
