function minSizeSubarray(nums, target) {
    const n = nums.length;
    const total = nums.reduce((a, b) => a + b, 0);
    const full = Math.floor(target / total);
    const rest = target % total;
    if (rest === 0) return full * n;
    let best = -1;
    let window = 0;
    let left = 0;
    for (let right = 0; right < 2 * n; right++) {
        window += nums[right % n];
        while (window > rest) {
            window -= nums[left % n];
            left++;
        }
        if (window === rest) {
            const length = right - left + 1;
            if (best < 0 || length < best) best = length;
        }
    }
    return best < 0 ? -1 : full * n + best;
}
