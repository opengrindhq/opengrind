/**
 * @param {number[]} heights
 * @param {number[][]} queries
 * @return {number[]}
 */
function leftmostBuildingQueries(heights, queries) {
    const n = heights.length;
    const answers = [];
    for (const [a, b] of queries) {
        let answer = -1;
        for (let j = 0; j < n; j++) {
            const reachesA = a === j || (a < j && heights[a] < heights[j]);
            const reachesB = b === j || (b < j && heights[b] < heights[j]);
            if (reachesA && reachesB) {
                answer = j;
                break;
            }
        }
        answers.push(answer);
    }
    return answers;
}
