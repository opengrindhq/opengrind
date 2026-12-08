function minimumSumSubarray(nums, l, r) {
    const n = nums.length;
    const total = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        total[i + 1] = total[i] + nums[i];
    }
    let best = -1;
    for (let start = 0; start < n; start++) {
        for (let len = l; len <= r && start + len <= n; len++) {
            const s = total[start + len] - total[start];
            if (s > 0 && (best === -1 || s < best)) {
                best = s;
            }
        }
    }
    return best;
}
