/**
 * @param {number[]} nums
 * @param {number} l
 * @param {number} r
 * @return {number}
 */
function countSubMultisets(nums, l, r) {
    const MOD = 1000000007n;
    const counts = new Map();
    let total = 0;
    for (const x of nums) {
        counts.set(x, (counts.get(x) || 0) + 1);
        total += x;
    }
    const zeros = counts.get(0) || 0;
    counts.delete(0);
    // ways[s] counts the sub-multisets of the values handled so far whose sum is s.
    let ways = new Array(total + 1).fill(0n);
    ways[0] = 1n;
    for (const [value, count] of counts) {
        // Running sums along each chain of sums that differ by value: summed[s] adds ways[s], ways[s - value], and so on.
        const summed = new Array(total + 1).fill(0n);
        for (let s = 0; s <= total; s++) {
            summed[s] = (ways[s] + (s >= value ? summed[s - value] : 0n)) % MOD;
        }
        // Taking 0 to count copies covers a window of count + 1 steps, so it is a difference of two running sums.
        const step = (count + 1) * value;
        const next = new Array(total + 1).fill(0n);
        for (let s = 0; s <= total; s++) {
            const back = s >= step ? summed[s - step] : 0n;
            next[s] = ((summed[s] - back) % MOD + MOD) % MOD;
        }
        ways = next;
    }
    let answer = 0n;
    for (let s = l; s <= r && s <= total; s++) {
        answer = (answer + ways[s]) % MOD;
    }
    return Number(answer * BigInt(zeros + 1) % MOD);
}
