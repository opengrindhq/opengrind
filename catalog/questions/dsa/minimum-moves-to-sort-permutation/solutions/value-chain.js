function minMoves(arr) {
    const n = arr.length;
    const pos = new Array(n + 1);
    for (let i = 0; i < n; i++) pos[arr[i]] = i;
    let best = 1, run = 1;
    for (let v = 2; v <= n; v++) {
        run = pos[v - 1] < pos[v] ? run + 1 : 1;
        best = Math.max(best, run);
    }
    return n - best;
}
