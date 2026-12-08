/**
 * @param {number[]} nums
 * @return {number}
 */
function findValidSplit(nums) {
    const n = nums.length;
    const primes = [];
    for (let p = 2; p <= 1000; p++) {
        let isPrime = true;
        for (let q = 2; q * q <= p; q++) {
            if (p % q === 0) {
                isPrime = false;
                break;
            }
        }
        if (isPrime) primes.push(p);
    }
    const first = new Map();
    const last = new Map();
    for (let i = 0; i < n; i++) {
        let x = nums[i];
        for (const p of primes) {
            if (p * p > x) break;
            if (x % p === 0) {
                if (!first.has(p)) first.set(p, i);
                last.set(p, i);
                while (x % p === 0) x /= p;
            }
        }
        if (x > 1) {
            if (!first.has(x)) first.set(x, i);
            last.set(x, i);
        }
    }
    // A prime blocks the cuts from its first position up to, but not including, its last position.
    const diff = new Array(n + 1).fill(0);
    for (const [p, lo] of first) {
        const hi = last.get(p);
        if (lo < hi) {
            diff[lo]++;
            diff[hi]--;
        }
    }
    let blocked = 0;
    for (let i = 0; i < n - 1; i++) {
        blocked += diff[i];
        if (blocked === 0) return i;
    }
    return -1;
}
