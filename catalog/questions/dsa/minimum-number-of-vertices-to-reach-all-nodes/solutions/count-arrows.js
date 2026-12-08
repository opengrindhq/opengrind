/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function findSmallestSetOfVertices(n, edges) {
    const arrowsIn = new Array(n).fill(0);
    for (const [, to] of edges) arrowsIn[to]++;
    const starts = [];
    for (let v = 0; v < n; v++) {
        if (arrowsIn[v] === 0) starts.push(v);
    }
    return starts;
}
