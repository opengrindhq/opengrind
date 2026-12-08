/**
 * @param {number[]} nums
 * @param {number[]} pattern
 * @return {number}
 */
function countMatchingSubarrays(nums, pattern) {
    // Only the direction of each step matters: -1, 0 or 1.
    const signs = [];
    for (let i = 0; i + 1 < nums.length; i++) {
        signs.push(Math.sign(nums[i + 1] - nums[i]));
    }
    const m = pattern.length;
    // fail[i]: the length of the longest proper prefix of the pattern that also ends at position i.
    const fail = new Array(m).fill(0);
    let k = 0;
    for (let i = 1; i < m; i++) {
        while (k > 0 && pattern[i] !== pattern[k]) k = fail[k - 1];
        if (pattern[i] === pattern[k]) k++;
        fail[i] = k;
    }
    let count = 0;
    k = 0;
    for (const s of signs) {
        while (k > 0 && s !== pattern[k]) k = fail[k - 1];
        if (s === pattern[k]) k++;
        if (k === m) {
            count++;
            k = fail[k - 1];
        }
    }
    return count;
}
