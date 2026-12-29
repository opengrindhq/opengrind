function minSizeSubarray(nums, target) {
    const n = nums.length;
    let best = -1;
    for (let start = 0; start < n; start++) {
        let total = 0;
        let length = 0;
        while (total < target) {
            total += nums[(start + length) % n];
            length++;
        }
        if (total === target && (best === -1 || length < best)) best = length;
    }
    return best;
}
