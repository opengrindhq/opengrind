/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function shortestDistanceAfterQueries(n, queries) {
    // into[city] lists the cities that have a new road ending at that city.
    const into = Array.from({ length: n }, () => []);
    const answer = [];
    for (const [u, v] of queries) {
        into[v].push(u);
        const dist = new Array(n).fill(0);
        for (let city = 1; city < n; city++) {
            let best = dist[city - 1] + 1;
            for (const start of into[city]) {
                best = Math.min(best, dist[start] + 1);
            }
            dist[city] = best;
        }
        answer.push(dist[n - 1]);
    }
    return answer;
}
