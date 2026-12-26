function minCost(arr, k) {
    const n = arr.length;
    const dp = new Array(n).fill(0);
    for (let j = 1; j < n; j++) {
        const first = Math.max(0, j - k);
        const totals = [];
        for (let i = first; i < j; i++) totals.push(dp[i] + Math.abs(arr[j] - arr[i]));
        dp[j] = totals.reduce((a, b) => Math.min(a, b));
    }
    return dp[n - 1];
}
