/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minMaxSums(nums, k) {
    const MOD = 1000000007n;
    const powMod = (b, e) => {
        let result = 1n;
        b %= MOD;
        while (e > 0n) {
            if (e & 1n) result = (result * b) % MOD;
            b = (b * b) % MOD;
            e >>= 1n;
        }
        return result;
    };
    const a = nums.map((v) => BigInt(v)).sort((x, y) => (x < y ? -1 : x > y ? 1 : 0));
    const n = a.length;
    const r = k - 2;

    const ways = new Array(n + 1).fill(0n);
    const prefix = new Array(n + 1).fill(0n);
    if (r >= 0) {
        const fact = new Array(n + 1).fill(1n);
        const inv = new Array(n + 1).fill(1n);
        for (let j = 1; j <= n; j++) fact[j] = (fact[j - 1] * BigInt(j)) % MOD;
        inv[n] = powMod(fact[n], MOD - 2n);
        for (let j = n; j >= 1; j--) inv[j - 1] = (inv[j] * BigInt(j)) % MOD;
        const choose = (m) => (m < r ? 0n : ((fact[m] * inv[r]) % MOD * inv[m - r]) % MOD);
        ways[0] = 1n;
        for (let m = 1; m <= n - 2; m++) {
            // Each old pick leaves the new element out or takes it, but a pick of r is full.
            const old = ways[m - 1];
            const full = choose(m - 1);
            ways[m] = (((2n * old - full) % MOD) + MOD) % MOD;
        }
    }

    let running = 0n;
    for (let m = 0; m < n - 1; m++) {
        running = (running + ways[m]) % MOD;
        prefix[m] = running;
    }
    const before = (x) => (x >= 0 ? prefix[x] : 0n);

    let total = 0n;
    for (let i = 0; i < n; i++) {
        const value = a[i];
        const asSmallest = before(n - 2 - i);
        const asLargest = before(i - 1);
        // Alone, it is both the smallest and the largest, so it counts twice.
        const added = (value * (2n + asSmallest + asLargest)) % MOD;
        total = (total + added) % MOD;
    }
    return Number(total);
}
