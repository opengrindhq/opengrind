/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} t
 * @param {number} target
 * @return {number}
 */
function frogPosition(n, edges, t, target) {
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const cameFrom = new Array(n + 1).fill(0);
    // chance[v]: how likely the frog is to be on v now.
    let chance = new Array(n + 1).fill(0);
    chance[1] = 1;
    for (let second = 1; second <= t; second++) {
        const later = new Array(n + 1).fill(0);
        for (let v = 1; v <= n; v++) {
            if (chance[v] === 0) continue;
            const ways = adj[v].length - (v === 1 ? 0 : 1);
            if (ways === 0) {
                // A dead end: the frog stays, and so does its chance.
                later[v] = chance[v];
                continue;
            }
            for (const w of adj[v]) {
                if (w !== cameFrom[v]) {
                    cameFrom[w] = v;
                    later[w] = chance[v] / ways;
                }
            }
        }
        chance = later;
    }
    return chance[target];
}
