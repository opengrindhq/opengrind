/**
 * @param {number} value
 * @param {number[]} primes
 * @return {number[]}
 */
function primeFactors(value, primes) {
    const found = [];
    for (const d of primes) {
        if (d * d > value) break;
        if (value % d === 0) {
            found.push(d);
            while (value % d === 0) value /= d;
        }
    }
    // What is left has no factor up to its square root, so it is 1 or a prime.
    if (value > 1) found.push(value);
    return found;
}

/**
 * @param {number[]} nums
 * @return {number}
 */
function findValidSplit(nums) {
    const n = nums.length;
    // Primes up to 1000 are enough to factor every value up to 10^6.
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
        const factors = primeFactors(nums[i], primes);
        for (const p of factors) {
            if (!first.has(p)) first.set(p, i);
            last.set(p, i);
        }
    }
    // A prime blocks the cuts from its first position up to, but not including, its last position.
    const diff = new Array(n + 1).fill(0);
    for (const [prime, lo] of first) {
        const hi = last.get(prime);
        if (lo < hi) {
            diff[lo]++;
            diff[hi]--;
        }
    }
    let blocked = 0;
    for (let cut = 0; cut < n - 1; cut++) {
        blocked += diff[cut];
        if (blocked === 0) return cut;
    }
    return -1;
}
