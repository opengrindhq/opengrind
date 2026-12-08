/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSelectedElements(nums) {
    const sorted = [...nums].sort((a, b) => a - b);
    // best[v] is the longest run of picked final values that ends exactly at v.
    const best = new Array(sorted[sorted.length - 1] + 2).fill(0);
    for (const value of sorted) {
        const keep = 1 + best[value - 1];
        const bump = 1 + best[value];
        best[value] = Math.max(best[value], keep);
        best[value + 1] = Math.max(best[value + 1], bump);
    }
    let answer = 0;
    for (const run of best) {
        answer = Math.max(answer, run);
    }
    return answer;
}
