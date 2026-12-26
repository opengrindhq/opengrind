function maximumBeauty(nums, k) {
    nums.sort((a, b) => a - b);
    const n = nums.length;
    let best = 0;
    const span = 2 * k;
    for (let left = 0; left < n; left++) {
        // nums[left] is the smallest of its group. Count the values within the span above it.
        let size = 0;
        for (let right = left; right < n; right++) {
            const gap = nums[right] - nums[left];
            if (gap <= span) {
                size++;
            } else {
                break;
            }
        }
        if (size > best) {
            best = size;
        }
    }
    return best;
}
