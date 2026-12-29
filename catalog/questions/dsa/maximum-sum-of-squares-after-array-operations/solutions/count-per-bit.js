/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxSum(nums, k) {
    // A square can pass 2^53, where plain numbers stop being exact, so the sums use BigInt.
    const MOD = 1000000007n;
    // counts[b] is how many numbers have bit b set.
    const counts = new Array(30).fill(0);
    for (const x of nums) {
        for (let b = 0; b < 30; b++) {
            if ((x >> b) & 1) counts[b]++;
        }
    }
    // leaving[c] adds up the bits that exactly c numbers have: value c is the last one to hold them.
    const leaving = new Array(nums.length + 2).fill(0n);
    let value = 0n;
    for (let b = 0; b < 30; b++) {
        if (counts[b] > 0) {
            value += 1n << BigInt(b);
            leaving[counts[b]] += 1n << BigInt(b);
        }
    }
    let total = 0n;
    for (let i = 1; i <= k; i++) {
        const best = value;  // the i-th largest value: every bit that at least i numbers have
        const square = best * best;
        total = (total + square) % MOD;
        value -= leaving[i];
    }
    return Number(total);
}
