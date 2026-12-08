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
        for (let i = 1; i <= n; i++) fact[i] = (fact[i - 1] * BigInt(i)) % MOD;
        inv[n] = powMod(fact[n], MOD - 2n);
        for (let i = n; i >= 1; i--) inv[i - 1] = (inv[i] * BigInt(i)) % MOD;
        const choose = (m) => (m < r ? 0n : ((fact[m] * inv[r]) % MOD * inv[m - r]) % MOD);
        ways[0] = 1n;
        for (let m = 1; m <= n; m++) {
            ways[m] = (((2n * ways[m - 1] - choose(m - 1)) % MOD) + MOD) % MOD;
        }
    }

    let running = 0n;
    for (let m = 0; m < n; m++) {
        running = (running + ways[m]) % MOD;
        prefix[m] = running;
    }
    const before = (x) => (x >= 0 ? prefix[x] : 0n);

    let total = 0n;
    for (let i = 0; i < n; i++) {
        total = (total + (2n * a[i]) % MOD + (a[i] * before(n - 2 - i)) % MOD + (a[i] * before(i - 1)) % MOD) % MOD;
    }
    return Number(total);
}
