/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} time
 * @param {number} change
 * @return {number}
 */
function secondMinimum(n, edges, time, change) {
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    // Fewest roads to each intersection, and the next larger road count that also reaches it.
    const first = new Array(n + 1).fill(-1);
    const second = new Array(n + 1).fill(-1);
    first[1] = 0;
    const queue = [[1, 0]];
    for (let head = 0; head < queue.length; head++) {
        const [u, d] = queue[head];
        for (const v of adj[u]) {
            const nd = d + 1;
            if (first[v] === -1) {
                first[v] = nd;
                queue.push([v, nd]);
            } else if (second[v] === -1 && nd > first[v]) {
                second[v] = nd;
                queue.push([v, nd]);
            }
        }
    }
    // The lights depend only on how many roads have been crossed, so walk that many roads.
    let t = 0;
    for (let road = 1; road <= second[n]; road++) {
        const phase = Math.floor(t / change);
        const leave = phase % 2 === 0 ? t : (phase + 1) * change; // an odd phase is red: wait for green
        t = leave + time;
    }
    return t;
}
