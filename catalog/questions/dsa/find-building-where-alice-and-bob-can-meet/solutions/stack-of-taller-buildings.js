/**
 * @param {number[]} heights
 * @param {number[][]} queries
 * @return {number[]}
 */
function leftmostBuildingQueries(heights, queries) {
    const n = heights.length;
    const answers = new Array(queries.length).fill(-1);
    // waiting[i] holds [query index, bar] for queries whose later building is i and that need a taller building after it.
    const waiting = Array.from({length: n}, () => []);
    queries.forEach(([x, y], qi) => {
        let a = x, b = y;
        if (a > b) {
            [a, b] = [b, a];
        }
        if (a === b || heights[a] < heights[b]) {
            answers[qi] = b;
        } else {
            waiting[b].push([qi, heights[a]]);
        }
    });
    // Records of the sweep: negated heights increase from bottom to top, with their building indexes alongside.
    const negHeights = [];
    const recordIndex = [];
    for (let i = n - 1; i >= 0; i--) {
        for (const [qi, bar] of waiting[i]) {
            let lo = 0, hi = negHeights.length;
            while (lo < hi) {
                const mid = (lo + hi) >> 1;
                if (negHeights[mid] < -bar) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            const p = lo;
            const nearest = p > 0 ? recordIndex[p - 1] : -1;
            answers[qi] = nearest;
        }
        while (negHeights.length > 0 && -negHeights[negHeights.length - 1] <= heights[i]) {
            negHeights.pop();
            recordIndex.pop();
        }
        negHeights.push(-heights[i]);
        recordIndex.push(i);
    }
    return answers;
}
