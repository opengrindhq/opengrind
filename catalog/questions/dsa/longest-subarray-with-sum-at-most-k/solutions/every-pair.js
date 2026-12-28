function longestSubarraySumAtMostK(nums, k) {
    let best = 0;
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let total = 0;
        let longest = 0;  // the longest run from this start with a sum of at most k
        for (let end = start; end < n; end++) {
            total += nums[end];
            if (total <= k) longest = end - start + 1;
        }
        best = Math.max(best, longest);
    }
    return best;
}
