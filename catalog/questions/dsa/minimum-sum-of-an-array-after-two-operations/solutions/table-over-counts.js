/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} op1
 * @param {number} op2
 * @return {number}
 */
function minArraySum(nums, k, op1, op2) {
    const INF = Infinity;
    // best[a][b]: the smallest sum so far after a halvings and b subtractions have been used.
    let best = Array.from({ length: op1 + 1 }, () => new Array(op2 + 1).fill(INF));
    best[0][0] = 0;
    for (let idx = 0; idx < nums.length; idx++) {
        const x = nums[idx];
        const half = Math.ceil(x / 2);
        // Each option: [halvings used, subtractions used, the value left at this position].
        const options = [[0, 0, x], [1, 0, half]];
        if (x >= k) options.push([0, 1, x - k]);
        const both = [];
        if (x >= k) both.push(Math.ceil((x - k) / 2));
        if (half >= k) both.push(half - k);
        if (both.length) options.push([1, 1, Math.min(...both)]);

        const next = Array.from({ length: op1 + 1 }, () => new Array(op2 + 1).fill(INF));
        // After idx values, at most idx halvings and idx subtractions have been used.
        for (let a = 0; a <= Math.min(op1, idx); a++) {
            for (let b = 0; b <= Math.min(op2, idx); b++) {
                const cur = best[a][b];
                if (cur === INF) continue;
                for (const [da, db, value] of options) {
                    const na = a + da, nb = b + db;
                    if (na <= op1 && nb <= op2 && cur + value < next[na][nb]) {
                        next[na][nb] = cur + value;
                    }
                }
            }
        }
        best = next;
    }
    let answer = INF;
    for (const row of best) for (const v of row) answer = Math.min(answer, v);
    return answer;
}
