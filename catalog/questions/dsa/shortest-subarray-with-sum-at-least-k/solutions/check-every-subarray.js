function shortestSubarray(nums, k) {
    let best = -1;
    for (let start = 0; start < nums.length; start++) {
        let total = 0;
        // The length of the shortest run from this start that reaches k. 0 means none has.
        let length = 0;
        for (let end = start; end < nums.length; end++) {
            total += nums[end];
            if (total >= k && length === 0) {
                length = end - start + 1;
            }
        }
        if (length > 0 && (best === -1 || length < best)) {
            best = length;
        }
    }
    return best;
}
