function countNicePairs(nums) {
    const MOD = 1000000007;
    const counts = new Map();
    for (const x of nums) {
        // Digit reversal of x, leading zeros dropped.
        let r = 0, t = x;
        while (t > 0) {
            r = r * 10 + (t % 10);
            t = Math.floor(t / 10);
        }
        const key = x - r;
        counts.set(key, (counts.get(key) || 0) + 1);
    }
    let total = 0;
    for (const c of counts.values()) {
        total = (total + c * (c - 1) / 2) % MOD;
    }
    return total;
}
