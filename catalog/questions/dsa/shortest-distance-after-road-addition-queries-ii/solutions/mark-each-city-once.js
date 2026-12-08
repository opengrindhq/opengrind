/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function shortestDistanceAfterQueries(n, queries) {
    const nextFree = Array.from({ length: n + 1 }, (_, i) => i);
    const find = (x) => {
        while (nextFree[x] !== x) {
            nextFree[x] = nextFree[nextFree[x]];
            x = nextFree[x];
        }
        return x;
    };
    let skipped = 0;
    const answer = [];
    for (const [u, v] of queries) {
        let x = find(u + 1);
        while (x < v) {
            skipped++;
            nextFree[x] = x + 1;
            x = find(x + 1);
        }
        answer.push(n - 1 - skipped);
    }
    return answer;
}
