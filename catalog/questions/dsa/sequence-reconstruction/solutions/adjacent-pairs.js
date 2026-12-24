/**
 * @param {number[]} nums
 * @param {number[][]} sequences
 * @return {boolean}
 */
function sequenceReconstruction(nums, sequences) {
    const n = nums.length;
    const seen = new Array(n + 1).fill(false);
    const pairs = new Set();  // every two neighbours inside a list, stored as first * (n + 1) + second
    for (const seq of sequences) {
        for (let j = 0; j < seq.length; j++) {
            seen[seq[j]] = true;
            if (j > 0) pairs.add(seq[j - 1] * (n + 1) + seq[j]);
        }
    }
    // A value no list mentions is not needed, so a shorter sequence than nums exists.
    for (let value = 1; value <= n; value++) {
        if (!seen[value]) return false;
    }
    for (let i = 0; i + 1 < n; i++) {
        const pair = nums[i] * (n + 1) + nums[i + 1];
        // If it is in no list, no list holds both values, and the two could swap places.
        if (!pairs.has(pair)) return false;
    }
    return true;
}
