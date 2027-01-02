/**
 * @param {number[][]} queries
 * @param {number} k
 * @return {number[]}
 */
function resultsArray(queries, k) {
    const seen = [];
    const out = [];
    for (const [x, y] of queries) {
        const distance = Math.abs(x) + Math.abs(y);
        seen.push(distance);
        const ordered = [...seen].sort((a, b) => a - b);
        const answer = ordered.length >= k ? ordered[k - 1] : -1;
        out.push(answer);
    }
    return out;
}
