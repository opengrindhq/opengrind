function minMoves(arr) {
    const n = arr.length;
    const pos = new Array(n + 1);
    for (let i = 0; i < n; i++) pos[arr[i]] = i;
    let best = 1, run = 1;
    for (let v = 2; v <= n; v++) {
        const before = pos[v - 1];
        const here = pos[v];
        run = before < here ? run + 1 : 1;
        best = Math.max(best, run);
    }
    const moves = n - best;
    return moves;
}
