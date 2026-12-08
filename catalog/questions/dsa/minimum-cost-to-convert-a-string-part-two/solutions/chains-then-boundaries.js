function minimumCost(source, target, original, changed, cost) {
    const INF = Infinity;
    // Number every distinct rule text.
    const ids = new Map();
    for (const text of original.concat(changed)) if (!ids.has(text)) ids.set(text, ids.size);
    const m = ids.size;

    // Cheapest chain of rules between every pair of texts.
    const dist = Array.from({ length: m }, () => new Array(m).fill(INF));
    for (let i = 0; i < m; i++) dist[i][i] = 0;
    original.forEach((text, r) => {
        const u = ids.get(text), v = ids.get(changed[r]);
        dist[u][v] = Math.min(dist[u][v], cost[r]);
    });
    for (let k = 0; k < m; k++)
        for (let i = 0; i < m; i++)
            for (let j = 0; j < m; j++)
                if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];

    // Prefix tree over the rule texts.
    const child = [new Array(26).fill(-1)];
    const finish = [-1];
    for (const [text, id] of ids) {
        let node = 0;
        for (const ch of text) {
            const c = ch.charCodeAt(0) - 97;
            if (child[node][c] < 0) {
                child[node][c] = child.length;
                child.push(new Array(26).fill(-1));
                finish.push(-1);
            }
            node = child[node][c];
        }
        finish[node] = id;
    }

    function textsAt(s, start) {
        const found = new Array(s.length - start + 1).fill(-1);
        let node = 0;
        for (let k = start; k < s.length; k++) {
            node = child[node][s.charCodeAt(k) - 97];
            if (node < 0) break;
            if (finish[node] >= 0) found[k - start + 1] = finish[node];
        }
        return found;
    }

    const n = source.length;
    const best = new Array(n + 1).fill(INF);
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        if (best[start] === INF) continue;
        if (source[start] === target[start]) best[start + 1] = Math.min(best[start + 1], best[start]);
        const fromSource = textsAt(source, start);
        const fromTarget = textsAt(target, start);
        for (let length = 1; start + length <= n; length++) {
            const a = fromSource[length], b = fromTarget[length];
            if (a >= 0 && b >= 0) best[start + length] = Math.min(best[start + length], best[start] + dist[a][b]);
        }
    }
    return best[n] === INF ? -1 : best[n];
}
