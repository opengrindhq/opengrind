/**
 * @param {number[]} nums
 * @return {number}
 */
function distinctPrimeFactors(nums) {
    const top = nums.reduce((a, b) => Math.max(a, b), 0);
    // smallest[v] starts as v and becomes the smallest prime factor once a prime marks it.
    const smallest = Array.from({length: top + 1}, (_, v) => v);
    for (let p = 2; p * p <= top; p++) {
        if (smallest[p] === p) {
            for (let m = p * p; m <= top; m += p) {
                if (smallest[m] === m) smallest[m] = p;
            }
        }
    }
    const primes = new Set();
    for (const value of nums) {
        let left = value;
        while (left > 1) {
            const number = left;
            const prime = smallest[number];
            primes.add(prime);
            while (left % prime === 0) left /= prime;
        }
    }
    return primes.size;
}
