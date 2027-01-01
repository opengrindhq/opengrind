/**
 * @param {number[][]} edges
 * @param {number} signalSpeed
 * @return {number[]}
 */
function countPairsOfConnectableServers(edges, signalSpeed) {
    const n = edges.length + 1;
    // adj[v] holds [neighbor, cable length] pairs.
    const adj = Array.from({length: n}, () => []);
    for (const [a, b, w] of edges) {
        adj[a].push([b, w]);
        adj[b].push([a, w]);
    }
    const answer = new Array(n).fill(0);
    for (let center = 0; center < n; center++) {
        let total = 0, squares = 0;
        for (const [first, w] of adj[center]) {
            // Servers behind this cable whose distance from the center is a multiple of the signal speed.
            let group = 0;
            const stack = [[first, center, w]];
            while (stack.length > 0) {
                const [v, parent, dist] = stack.pop();
                const rest = dist % signalSpeed;
                if (rest === 0) {
                    group++;
                }
                for (const [u, wu] of adj[v]) {
                    if (u !== parent) {
                        stack.push([u, v, dist + wu]);
                    }
                }
            }
            total += group;
            squares += group * group;
        }
        // Pairs with one server behind each of two different cables.
        answer[center] = (total * total - squares) / 2;
    }
    return answer;
}
