function countPairs(nums) {
    const sizes = nums.map((x) => Math.abs(x)).sort((a, b) => a - b);
    let total = 0;
    for (let i = 0; i < sizes.length; i++) {
        const key = 2 * sizes[i];
        let lo = 0, hi = sizes.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (sizes[mid] <= key) lo = mid + 1;
            else hi = mid;
        }
        total += lo - i - 1;
    }
    return total;
}
