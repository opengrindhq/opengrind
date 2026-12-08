/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function maximumSubarrayXor(nums, queries) {
    const n = nums.length;
    // Group the queries by their left end, so one pass from the right answers them all.
    const asked = Array.from({ length: n }, () => []);
    queries.forEach(([lo, hi], i) => asked[lo].push([hi, i]));
    const answer = new Array(queries.length).fill(0);
    let scoreBelow = new Array(n).fill(0);
    let bestBelow = new Array(n).fill(0);
    for (let lo = n - 1; lo >= 0; lo--) {
        const score = new Array(n).fill(0);
        const best = new Array(n).fill(0);
        score[lo] = nums[lo];
        for (let hi = lo + 1; hi < n; hi++) {
            score[hi] = score[hi - 1] ^ scoreBelow[hi];
        }
        let prefixMax = 0;
        for (let hi = lo; hi < n; hi++) {
            prefixMax = Math.max(prefixMax, score[hi]);
            best[hi] = Math.max(prefixMax, bestBelow[hi]);
        }
        for (const [hi, i] of asked[lo]) {
            answer[i] = best[hi];
        }
        scoreBelow = score;
        bestBelow = best;
    }
    return answer;
}
