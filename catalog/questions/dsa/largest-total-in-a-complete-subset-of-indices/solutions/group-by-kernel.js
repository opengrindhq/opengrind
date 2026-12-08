function maximumSum(nums) {
    const n = nums.length;
    const kernel = Array.from({ length: n + 1 }, (_, i) => i);
    for (let d = 2; d * d <= n; d++) {
        const sq = d * d;
        for (let m = sq; m <= n; m += sq) {
            while (kernel[m] % sq === 0) kernel[m] /= sq;
        }
    }
    const sums = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) sums[kernel[i]] += nums[i - 1];
    return Math.max(...sums);
}
