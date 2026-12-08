function lengthOfLongestSubsequence(nums, target) {
    // best[s] is the most values that add up to s, or -1 when no picks reach s yet.
    const best = new Array(target + 1).fill(-1);
    best[0] = 0;
    for (const x of nums) {
        for (let s = target; s >= x; s--) {
            if (best[s - x] >= 0) best[s] = Math.max(best[s], best[s - x] + 1);
        }
    }
    return best[target];
}
