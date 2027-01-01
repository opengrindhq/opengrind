/**
 * @param {number[][]} edges
 * @param {number} signalSpeed
 * @return {number[]}
 */
function countPairsOfConnectableServers(edges, signalSpeed) {
    const n = edges.length + 1;
    const adj = Array.from({length: n}, () => []);
    for (const [a, b, w] of edges) {
        adj[a].push([b, w]);
        adj[b].push([a, w]);
    }
    const answer = [];
    for (let center = 0; center < n; center++) {
        // Walk the tree from the center to learn each server's distance and the route back to the center.
        const parent = new Array(n).fill(-1);
        const dist = new Array(n).fill(0);
        const order = [center];
        for (const v of order) {
            for (const [u, w] of adj[v]) {
                if (u !== parent[v]) {
                    parent[u] = v;
                    dist[u] = dist[v] + w;
                    order.push(u);
                }
            }
        }

        // The cables on the way from server v back to the center, each as the text "smaller-larger".
        const route = (v) => {
            const cables = new Set();
            while (parent[v] !== -1) {
                cables.add(`${Math.min(v, parent[v])}-${Math.max(v, parent[v])}`);
                v = parent[v];
            }
            return cables;
        };

        const good = [];
        for (let v = 0; v < n; v++) {
            if (v !== center && dist[v] % signalSpeed === 0) {
                good.push(v);
            }
        }
        let count = 0;
        for (let i = 0; i < good.length; i++) {
            for (let j = i + 1; j < good.length; j++) {
                const other = route(good[j]);
                if ([...route(good[i])].every((cable) => !other.has(cable))) {
                    count++;
                }
            }
        }
        answer.push(count);
    }
    return answer;
}
