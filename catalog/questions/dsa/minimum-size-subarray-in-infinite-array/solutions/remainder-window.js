function minSizeSubarray(nums, target) {
    const n = nums.length;
    const total = nums.reduce((a, b) => a + b, 0);
    const full = Math.floor(target / total);
    const rest = target % total;
    if (rest === 0) return full * n;
    const doubled = nums.concat(nums);
    let best = -1;
    let left = 0;
    let window = 0;
    for (let right = 0; right < 2 * n; right++) {
        window += doubled[right];
        while (window > rest) {
            window -= doubled[left];
            left++;
        }
        if (window === rest) {
            const length = right - left + 1;
            if (best === -1 || length < best) best = length;
        }
    }
    return best === -1 ? -1 : full * n + best;
}
