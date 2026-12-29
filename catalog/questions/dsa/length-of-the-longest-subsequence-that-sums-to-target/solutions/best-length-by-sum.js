function lengthOfLongestSubsequence(nums, target) {
    // best[s] is the most values that add up to s, or -1 when no picks reach s yet.
    const best = new Array(target + 1).fill(-1);
    best[0] = 0;
    for (const x of nums) {
        // Go down from target, so x is picked at most once.
        for (let s = target; s >= x; s--) {
            const rest = s - x; // what the values before x must add up to
            if (best[rest] >= 0) best[s] = Math.max(best[s], best[rest] + 1);
        }
    }
    return best[target];
}
