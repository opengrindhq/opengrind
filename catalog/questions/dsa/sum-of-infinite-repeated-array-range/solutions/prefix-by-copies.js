/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function repeatedRangeSums(nums, queries) {
    const MOD = 1000000007n;
    const n = nums.length;
    // prefix[k] is the sum of the first k values of nums.
    const prefix = [0n];
    for (const value of nums) {
        prefix.push(prefix[prefix.length - 1] + BigInt(value));
    }
    const copySum = prefix[n];
    // The sum of positions 1 to x, reduced.
    const upto = (x) => {
        const copies = BigInt(Math.floor(x / n));
        const rem = x % n;
        const leftover = prefix[rem];
        const total = copies * copySum + leftover;
        return total % MOD;
    };
    const answers = [];
    for (const [l, r] of queries) {
        const upToR = upto(r);
        const beforeL = upto(l - 1);
        let answer = (upToR - beforeL) % MOD;
        if (answer < 0n) answer += MOD;
        answers.push(Number(answer));
    }
    return answers;
}
