/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function shortestDistanceAfterQueries(n, queries) {
    // nextFree[c] is c while no road skips city c; once one does, it points further along.
    const nextFree = Array.from({ length: n + 1 }, (_, c) => c);
    const find = (at) => {
        while (nextFree[at] !== at) {
            // Shorten the way for later visits, then take the jump.
            nextFree[at] = nextFree[nextFree[at]];
            at = nextFree[at];
        }
        return at;
    };
    let skipped = 0;
    const answer = [];
    for (const [u, v] of queries) {
        const first = u + 1;
        let found = find(first);
        while (found < v) {
            const city = found;
            nextFree[city] = city + 1;
            skipped++;
            found = find(city + 1);
        }
        answer.push(n - 1 - skipped);
    }
    return answer;
}
