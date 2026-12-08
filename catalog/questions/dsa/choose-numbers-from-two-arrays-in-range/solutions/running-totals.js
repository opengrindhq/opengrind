function countBalancedWays(nums1, nums2) {
    const MOD = 1000000007;
    let ways = new Map();
    let total = 0;
    for (let i = 0; i < nums1.length; i++) {
        const a = nums1[i], c = nums2[i];
        const nxt = new Map();
        const add = (key, w) => nxt.set(key, ((nxt.get(key) || 0) + w) % MOD);
        for (const [b, w] of ways) {
            add(b + a, w);
            add(b - c, w);
        }
        add(a, 1);
        add(-c, 1);
        ways = nxt;
        total = (total + (ways.get(0) || 0)) % MOD;
    }
    return total;
}
