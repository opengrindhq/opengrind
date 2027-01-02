function maximumSum(nums) {
    const n = nums.length;
    // leftover[i] is the squarefree part of i: every square factor of i is divided out.
    const leftover = Array.from({ length: n + 1 }, (_, i) => i);
    for (let d = 2; d * d <= n; d++) {
        const sq = d * d;
        for (let m = sq; m <= n; m += sq) {
            while (leftover[m] % sq === 0) leftover[m] /= sq;
        }
    }
    // Two positions multiply to a square exactly when their leftovers match.
    const sums = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        const k = leftover[i];
        const value = nums[i - 1];
        const total = sums[k] + value;
        sums[k] = total;
    }
    return Math.max(...sums);
}
