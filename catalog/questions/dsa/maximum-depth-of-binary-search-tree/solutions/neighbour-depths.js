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
        const last = arr[i];
        const lo = prv[last], hi = nxt[last];
        before[last] = lo;
        after[last] = hi;
        nxt[lo] = hi;
        prv[hi] = lo;
    }
    const depth = new Array(n + 2).fill(0);
    let best = 0;
    for (const x of arr) {
        const small = before[x], large = after[x];
        depth[x] = 1 + Math.max(depth[small], depth[large]);
        best = Math.max(best, depth[x]);
    }
    return best;
}
