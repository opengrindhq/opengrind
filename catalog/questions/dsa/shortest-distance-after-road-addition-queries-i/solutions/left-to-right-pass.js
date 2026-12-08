/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function shortestDistanceAfterQueries(n, queries) {
    const roadsFrom = Array.from({ length: n }, () => []);
    for (let i = 0; i + 1 < n; i++) {
        roadsFrom[i].push(i + 1);
    }
    const answer = [];
    for (const [u, v] of queries) {
        roadsFrom[u].push(v);
        const dist = new Array(n).fill(n);
        dist[0] = 0;
        for (let city = 0; city < n - 1; city++) {
            for (const next of roadsFrom[city]) {
                dist[next] = Math.min(dist[next], dist[city] + 1);
            }
        }
        answer.push(dist[n - 1]);
    }
    return answer;
}
