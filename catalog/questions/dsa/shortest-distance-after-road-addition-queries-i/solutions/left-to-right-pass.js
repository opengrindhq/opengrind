/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function shortestDistanceAfterQueries(n, queries) {
    const unreachable = Infinity;
    const roadsFrom = Array.from({ length: n }, () => []);
    for (let i = 0; i + 1 < n; i++) {
        roadsFrom[i].push(i + 1);
    }
    const answer = [];
    for (const [u, v] of queries) {
        roadsFrom[u].push(v);
        const dist = new Array(n).fill(unreachable);
        dist[0] = 0;
        for (let city = 0; city < n - 1; city++) {
            // Every road into this city starts at a lower number, so dist[city] is final.
            for (const target of roadsFrom[city]) {
                const steps = dist[city] + 1;
                if (steps < dist[target]) {
                    dist[target] = steps;
                }
            }
        }
        answer.push(dist[n - 1]);
    }
    return answer;
}
