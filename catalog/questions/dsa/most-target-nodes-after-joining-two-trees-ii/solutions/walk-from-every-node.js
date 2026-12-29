/**
 * @param {number[][]} edges1
 * @param {number[][]} edges2
 * @return {number[]}
 */
function maxTargetNodes(edges1, edges2) {
    const links1 = neighbours(edges1);
    const links2 = neighbours(edges2);
    const ownCounts = [];
    for (let i = 0; i < links1.length; i++) {
        let own = 0;
        for (const d of walk(links1, i)) {
            if (d % 2 === 0) own++;
        }
        ownCounts.push(own);
    }
    let bestGain = 0;
    for (let partner = 0; partner < links2.length; partner++) {
        let gain = 0;
        for (const d of walk(links2, partner)) {
            // i is one edge away from its partner, so it is one step further from every node than the partner is.
            const fromI = d + 1;
            if (fromI % 2 === 0) gain++;
        }
        bestGain = Math.max(bestGain, gain);
    }
    return ownCounts.map((own) => own + bestGain);
}

function neighbours(edges) {
    const links = Array.from({ length: edges.length + 1 }, () => []);
    for (const [a, b] of edges) {
        links[a].push(b);
        links[b].push(a);
    }
    return links;
}

// The number of steps from start to every node of its tree.
function walk(links, start) {
    const dist = new Array(links.length).fill(-1);
    dist[start] = 0;
    const queue = [start];
    for (let head = 0; head < queue.length; head++) {
        const v = queue[head];
        for (const u of links[v]) {
            if (dist[u] < 0) {
                dist[u] = dist[v] + 1;
                queue.push(u);
            }
        }
    }
    return dist;
}
