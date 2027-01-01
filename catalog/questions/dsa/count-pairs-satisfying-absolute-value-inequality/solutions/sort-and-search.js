function countPairs(nums) {
    const sizes = nums.map((x) => Math.abs(x)).sort((a, b) => a - b);
    let total = 0;
    for (let i = 0; i < sizes.length; i++) {
        const limit = 2 * sizes[i];
        let lo = 0, hi = sizes.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (sizes[mid] <= limit) lo = mid + 1;
            else hi = mid;
        }
        const end = lo;
        const passing = end - i - 1;
        total += passing;
    }
    return total;
}
