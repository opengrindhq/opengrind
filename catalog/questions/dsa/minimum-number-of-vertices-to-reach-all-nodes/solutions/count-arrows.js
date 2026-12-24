/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function findSmallestSetOfVertices(n, edges) {
    const arrowsIn = new Array(n).fill(0);
    for (const [u, v] of edges) arrowsIn[v]++;
    const starts = [];
    for (let v = 0; v < n; v++) {
        if (arrowsIn[v] === 0) starts.push(v);
    }
    return starts;
}
