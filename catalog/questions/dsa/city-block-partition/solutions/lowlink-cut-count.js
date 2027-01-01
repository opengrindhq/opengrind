function criticalBlocks(top, bottom) {
    const n = top.length;
    const total = 2 * n;
    const isOpen = new Array(total).fill(false);
    for (let c = 0; c < n; c++) {
        isOpen[c] = top[c] === '.';
        isOpen[n + c] = bottom[c] === '.';
    }
    let start = -1;
    for (let v = 0; v < total; v++) {
        if (isOpen[v]) { start = v; break; }
    }
    if (start < 0) return 0;
    const adj = Array.from({length: total}, () => []);
    for (let v = 0; v < total; v++) {
        if (!isOpen[v]) continue;
        const c = v % n;
        const partner = v < n ? v + n : v - n;
        if (isOpen[partner]) adj[v].push(partner);
        if (c > 0 && isOpen[v - 1]) adj[v].push(v - 1);
        if (c < n - 1 && isOpen[v + 1]) adj[v].push(v + 1);
    }
    const disc = new Array(total).fill(-1);
    const low = new Array(total).fill(-1);
    const parent = new Array(total).fill(-1);
    const cuts = new Array(total).fill(0);
    const nxt = new Array(total).fill(0);
    const path = [start];
    disc[start] = low[start] = 0;
    let timer = 1;
    let reach;  // the low worked out at this step
    while (path.length > 0) {
        const v = path[path.length - 1];
        if (nxt[v] < adj[v].length) {
            const w = adj[v][nxt[v]++];
            if (disc[w] === -1) {
                parent[w] = v;
                disc[w] = low[w] = reach = timer++;
                path.push(w);
            } else if (w !== parent[v]) {
                low[v] = reach = Math.min(low[v], disc[w]);
            }
        } else {
            path.pop();
            const p = parent[v];
            if (p !== -1) {
                if (low[v] >= disc[p]) cuts[p]++;
                low[p] = reach = Math.min(low[p], low[v]);
            }
        }
    }
    let count = 0;
    for (let v = 0; v < total; v++) {
        if (isOpen[v]) {
            const pieces = parent[v] === -1 ? cuts[v] : cuts[v] + 1;
            if (pieces === 3) count++;
        }
    }
    return count;
}
