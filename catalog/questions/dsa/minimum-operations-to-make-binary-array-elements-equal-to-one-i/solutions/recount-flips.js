/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const n = nums.length;
    const starts = [];
    for (let i = 0; i < n; i++) {
        let covering = 0;
        for (const s of starts) {
            if (s <= i && i <= s + 2) covering++;
        }
        const reads = (nums[i] + covering) % 2;
        if (reads === 0) {
            if (i + 2 >= n) return -1;
            starts.push(i);
        }
    }
    return starts.length;
}
