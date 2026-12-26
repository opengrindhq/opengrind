function rangeSum(nums, n, left, right) {
    const MOD = 1000000007;
    let largest = 0; // no piece adds up to more than the whole array
    for (const x of nums) largest += x;
    const count = new Array(largest + 1).fill(0);
    for (let i = 0; i < n; i++) {
        let total = 0;
        for (let j = i; j < n; j++) {
            total += nums[j];
            count[total]++;
        }
    }
    // Walk the values in order. Value v fills positions first to last of the sorted list.
    let seen = 0, answer = 0;
    for (let v = 1; v <= largest; v++) {
        const c = count[v];
        if (c === 0) continue;
        const first = seen + 1;
        const last = seen + c;
        const lo = Math.max(first, left);
        const hi = Math.min(last, right);
        if (lo <= hi) {
            const inside = hi - lo + 1;
            answer += v * inside;
        }
        seen = last;
    }
    return answer % MOD;
}
