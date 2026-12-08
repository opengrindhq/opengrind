function minimumSubarrayLength(nums, k) {
    let best = -1;
    for (let start = 0; start < nums.length; start++) {
        let value = 0;
        for (let end = start; end < nums.length; end++) {
            value |= nums[end];
            if (value >= k) {
                const length = end - start + 1;
                if (best === -1 || length < best) best = length;
                break;
            }
        }
    }
    return best;
}
