/**
 * @param {number} n
 * @param {number[][]} roads
 * @return {number}
 */
function minScore(n, roads) {
    const adjacent = Array.from({ length: n + 1 }, () => []);
    for (const [a, b, length] of roads) {
        adjacent[a].push([b, length]);
        adjacent[b].push([a, length]);
    }

    const seen = new Array(n + 1).fill(false);
    seen[1] = true;
    const pending = [1];
    let shortest = Infinity;
    for (let head = 0; head < pending.length; head++) {
        const city = pending[head];
        for (const [other, length] of adjacent[city]) {
            // A route may reuse roads, so every road the walk touches counts.
            shortest = Math.min(shortest, length);
            if (!seen[other]) {
                seen[other] = true;
                pending.push(other);
            }
        }
    }
    return shortest;
}
