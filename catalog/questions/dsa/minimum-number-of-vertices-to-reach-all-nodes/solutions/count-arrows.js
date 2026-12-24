/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function findSmallestSetOfVertices(n, edges) {
    const arrowsIn = new Array(n).fill(0);
    for (const [u, v] of edges) arrowsIn[v]++;
    const starts = [];
    for (let node = 0; node < n; node++) {
        if (arrowsIn[node] === 0) starts.push(node);
    }
    return starts;
}
