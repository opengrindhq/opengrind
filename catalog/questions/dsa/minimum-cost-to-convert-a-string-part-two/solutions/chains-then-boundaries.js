const INF = Infinity;

function minimumCost(source, target, original, changed, cost) {
    // Number every rule text, and find the cheapest chain of rules between each pair of texts.
    const ids = new Map();
    for (const text of original.concat(changed)) if (!ids.has(text)) ids.set(text, ids.size);
    const dist = cheapestChains(ids, original, changed, cost);

    // A prefix tree over the rule texts. finish[node] is the text that ends there, or -1.
    const [child, finish] = buildTree(ids);

    // best[p] is the least cost to put the first p letters right.
    const n = source.length;
    const best = new Array(n + 1).fill(INF);
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        if (best[start] === INF) continue;
        if (source[start] === target[start]) best[start + 1] = Math.min(best[start + 1], best[start]);
        // Walk both strings down the tree together, one letter a pass.
        let x = 0, y = 0;
        for (let stop = start + 1; stop <= n; stop++) {
            x = child[x].get(source[stop - 1]) ?? -1;
            y = child[y].get(target[stop - 1]) ?? -1;
            if (x < 0 || y < 0) break;
            if (finish[x] >= 0 && finish[y] >= 0) {
                const chain = dist[finish[x]][finish[y]];
                best[stop] = Math.min(best[stop], best[start] + chain);
            }
        }
    }
    return best[n] === INF ? -1 : best[n];
}

function cheapestChains(ids, original, changed, cost) {
    const m = ids.size;
    const dist = Array.from({ length: m }, () => new Array(m).fill(INF));
    for (let a = 0; a < m; a++) dist[a][a] = 0;
    for (let r = 0; r < original.length; r++) {
        const a = ids.get(original[r]), b = ids.get(changed[r]);
        dist[a][b] = Math.min(dist[a][b], cost[r]);
    }
    for (let k = 0; k < m; k++)
        for (let i = 0; i < m; i++)
            if (dist[i][k] < INF)
                for (let j = 0; j < m; j++)
                    if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
    return dist;
}

function buildTree(ids) {
    const child = [new Map()], finish = [-1];
    for (const [text, number] of ids) {
        let node = 0;
        for (const letter of text) {
            if (!child[node].has(letter)) {
                child[node].set(letter, child.length);
                child.push(new Map());
                finish.push(-1);
            }
            node = child[node].get(letter);
        }
        finish[node] = number;
    }
    return [child, finish];
}
