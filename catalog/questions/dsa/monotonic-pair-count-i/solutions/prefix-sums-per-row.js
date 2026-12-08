function countOfPairs(nums) {
    const MOD = 1000000007;
    let ways = new Array(nums[0] + 1).fill(1);
    for (let i = 1; i < nums.length; i++) {
        const rise = Math.max(0, nums[i] - nums[i - 1]);
        const running = [];
        let total = 0;
        for (const count of ways) {
            total = (total + count) % MOD;
            running.push(total);
        }
        const last = ways.length - 1;
        const next = [];
        for (let v = 0; v <= nums[i]; v++) {
            const u = Math.min(v - rise, last);
            next.push(u >= 0 ? running[u] : 0);
        }
        ways = next;
    }
    return ways.reduce((sum, w) => (sum + w) % MOD, 0);
}
