/**
 * @param {number[]} nums
 * @return {number}
 */
function sumOfGoodSubsequences(nums) {
    const MOD = 1000000007;
    const good = [];  // every good subsequence so far
    let answer = 0;
    for (const x of nums) {
        // x can follow only a subsequence whose last number is one away from it.
        const joined = good.filter((seq) => Math.abs(seq[seq.length - 1] - x) === 1);
        const made = [[x], ...joined.map((seq) => [...seq, x])];
        let added = 0;
        for (const seq of made) {
            for (const value of seq) added += value;
        }
        for (const seq of made) good.push(seq);
        answer = (answer + added) % MOD;
    }
    return answer;
}
