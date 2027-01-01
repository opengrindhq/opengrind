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
            const withoutLast = score[hi - 1];
            const withoutFirst = scoreBelow[hi];
            score[hi] = withoutLast ^ withoutFirst;
        }
        let startsHere = 0; // the best score of a subarray that starts at lo and ends by hi
        for (let hi = lo; hi < n; hi++) {
            startsHere = Math.max(startsHere, score[hi]);
            const startsLater = bestBelow[hi];
            best[hi] = Math.max(startsHere, startsLater);
        }
        for (const [hi, i] of asked[lo]) {
            answer[i] = best[hi];
        }
        scoreBelow = score;
        bestBelow = best;
    }
    return answer;
}
