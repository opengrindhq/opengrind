function rangeSum(nums, n, left, right) {
    const MOD = 1000000007;
    let total = 0;
    for (const x of nums) total += x;
    const count = new Array(total + 1).fill(0);
    for (let i = 0; i < n; i++) {
        let sum = 0;
        for (let j = i; j < n; j++) {
            sum += nums[j];
            count[sum]++;
        }
    }
    // Value v fills the positions seen+1 .. seen+c in the sorted list.
    let seen = 0, answer = 0;
    for (let v = 1; v <= total; v++) {
        const c = count[v];
        if (c === 0) continue;
        const lo = Math.max(seen + 1, left);
        const hi = Math.min(seen + c, right);
        if (lo <= hi) answer += v * (hi - lo + 1);
        seen += c;
    }
    return answer % MOD;
}
