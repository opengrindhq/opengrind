function rangeSum(nums, n, left, right) {
    const MOD = 1000000007;
    const sums = [];
    for (let i = 0; i < n; i++) {
        let total = 0;
        for (let j = i; j < n; j++) {
            total += nums[j];
            sums.push(total);
        }
    }
    sums.sort((a, b) => a - b);
    let answer = 0;
    for (let p = left - 1; p < right; p++) answer += sums[p];
    return answer % MOD;
}
