/**
 * @param {number[]} nums
 * @param {number} l
 * @param {number} r
 * @return {number}
 */
function countSubMultisets(nums, l, r) {
    const MOD = 1000000007;
    const counts = new Map();
    let total = 0;
    for (const x of nums) {
        counts.set(x, (counts.get(x) || 0) + 1);
        total += x;
    }
    const zeros = counts.get(0) || 0;
    counts.delete(0);
    // With no values there is one way to make 0, the empty sub-multiset, and no way to make anything else.
    const noValues = new Array(total + 1).fill(0);
    noValues[0] = 1;
    // ways[s] counts the sub-multisets of the values handled so far whose sum is s.
    let ways = noValues;
    for (const [value, count] of counts) {
        const before = ways;
        // running[s] adds before[s], before[s - value], before[s - 2 * value], and so on.
        const running = new Array(total + 1).fill(0);
        ways = new Array(total + 1).fill(0);
        const step = (count + 1) * value;
        for (let s = 0; s <= total; s++) {
            const near = s - value;
            const sofar = (before[s] + (near >= 0 ? running[near] : 0)) % MOD;
            running[s] = sofar;
            // The boxes from s - step back would need more than count copies, so take them off.
            const far = s - step;
            const extra = far >= 0 ? running[far] : 0;
            const made = (sofar - extra + MOD) % MOD;
            ways[s] = made;
        }
    }
    // Each zero can be in or out without changing the sum: zeros + 1 choices.
    let answer = 0;
    for (let s = l; s <= r && s <= total; s++) {
        answer = (answer + ways[s]) % MOD;
    }
    // (10^9 + 7) * (zeros + 1) stays far below 2^53, so a plain number is exact.
    answer = (answer * (zeros + 1)) % MOD;
    return answer;
}
