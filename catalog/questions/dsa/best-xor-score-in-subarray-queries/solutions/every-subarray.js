/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function maximumSubarrayXor(nums, queries) {
    const answer = [];
    for (const [lo, hi] of queries) {
        let best = 0;
        for (let start = lo; start <= hi; start++) {
            const scores = []; // the score of every subarray that begins at start
            for (let end = start; end <= hi; end++) {
                // Apply the rounds literally to this subarray until one number is left.
                const values = nums.slice(start, end + 1);
                while (values.length > 1) {
                    for (let i = 0; i + 1 < values.length; i++) {
                        values[i] ^= values[i + 1];
                    }
                    values.pop();
                }
                scores.push(values[0]);
            }
            best = Math.max(best, ...scores);
        }
        answer.push(best);
    }
    return answer;
}
