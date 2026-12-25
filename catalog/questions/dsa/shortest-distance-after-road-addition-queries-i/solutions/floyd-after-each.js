/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function shortestDistanceAfterQueries(n, queries) {
    // After each query, recompute the distance between every pair of cities from scratch.
    const unreachable = Infinity;
    const roads = Array.from({ length: n }, () => new Array(n).fill(false));
    for (let i = 0; i + 1 < n; i++) {
        roads[i][i + 1] = true;
    }
    const answer = [];
    for (const [u, v] of queries) {
        roads[u][v] = true;
        const dist = Array.from({ length: n }, (_, a) =>
            Array.from({ length: n }, (_, b) => (a === b ? 0 : roads[a][b] ? 1 : unreachable)));
        for (let middle = 0; middle < n; middle++) {
            for (let a = 0; a < n; a++) {
                for (let b = 0; b < n; b++) {
                    if (dist[a][middle] + dist[middle][b] < dist[a][b]) {
                        dist[a][b] = dist[a][middle] + dist[middle][b];
                    }
                }
            }
        }
        answer.push(dist[0][n - 1]);
    }
    return answer;
}
