/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSelectedElements(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    // best[v] is the longest run of picked final values that ends exactly at v.
    const best = new Array(ordered[ordered.length - 1] + 2).fill(0);
    for (const value of ordered) {
        const raised = value + 1;
        // All three are read before anything is written, so this element is used only once.
        const below = best[value - 1];
        const here = best[value];
        const above = best[raised];
        const keep = 1 + below;
        const bump = 1 + here;
        best[value] = Math.max(here, keep);
        best[raised] = Math.max(above, bump);
    }
    let answer = 0;
    for (const run of best) {
        answer = Math.max(answer, run);
    }
    return answer;
}
