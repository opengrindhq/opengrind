function maxDepth(arr) {
    const n = arr.length;
    const prv = [], nxt = [];
    for (let v = 0; v <= n + 1; v++) {
        prv.push(v - 1);
        nxt.push(v + 1);
    }
    const before = new Array(n + 2).fill(0);
    const after = new Array(n + 2).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const x = arr[i];
        before[x] = prv[x];
        after[x] = nxt[x];
        nxt[prv[x]] = nxt[x];
        prv[nxt[x]] = prv[x];
    }
    const depth = new Array(n + 2).fill(0);
    let best = 0;
    for (const x of arr) {
        depth[x] = 1 + Math.max(depth[before[x]], depth[after[x]]);
        best = Math.max(best, depth[x]);
    }
    return best;
}
