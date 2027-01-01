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
        ways = new Array(total + 1).fill(0);
        for (let s = 0; s <= total; s++) {
            // Try every number of copies. The values before this one must make what is left.
            let made = 0;
            for (let copies = 0; copies <= count; copies++) {
                const left = s - copies * value;
                if (left < 0) {
                    break;
                }
                made += before[left];
            }
            made %= MOD;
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
