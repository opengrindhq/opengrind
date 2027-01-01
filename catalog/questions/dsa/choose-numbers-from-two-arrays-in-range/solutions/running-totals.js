function countBalancedWays(nums1, nums2) {
    const MOD = 1000000007;
    let ways = new Map();  // difference -> how many splits ending at the last index have it
    let total = 0;
    for (let i = 0; i < nums1.length; i++) {
        const a = nums1[i], c = nums2[i];
        const nxt = new Map();
        const add = (diff, count) => nxt.set(diff, ((nxt.get(diff) || 0) + count) % MOD);
        // A new range starts here: take a alone, or c alone.
        add(a, 1);
        add(-c, 1);
        // Every split that ended one index earlier goes on, both ways.
        for (const [diff, count] of ways) {
            const up = diff + a, down = diff - c;
            add(up, count);
            add(down, count);
        }
        ways = nxt;
        const good = ways.get(0) || 0;
        total = (total + good) % MOD;
    }
    return total;
}
