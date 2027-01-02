function minReverseOperations(n, p, banned, k) {
    // Cell q is index floor(q / 2) in the list of cells that share its parity. Each list has a skip pointer
    // per index: following it jumps over cells that were already reached or are banned.
    const size = [Math.floor((n + 1) / 2), Math.floor(n / 2)];
    const skip = [[], []];
    for (let par = 0; par < 2; par++) {
        for (let i = 0; i <= size[par]; i++) skip[par].push(i);
    }
    const findFree = (par, start) => {
        const arr = skip[par];
        let root = start;
        while (arr[root] !== root) root = arr[root];
        let i = start;
        while (arr[i] !== root) {  // path compression
            const nextI = arr[i];
            arr[i] = root;
            i = nextI;
        }
        return root;
    };
    const take = (cell) => {
        skip[cell % 2][Math.floor(cell / 2)] = Math.floor(cell / 2) + 1;
    };
    for (const c of banned) take(c);
    const dist = new Array(n).fill(-1);
    dist[p] = 0;
    take(p);
    const order = [p];
    for (let head = 0; head < order.length; head++) {
        const q = order[head];
        const moves = dist[q] + 1;
        const lo = Math.max(0, q - k + 1);
        const hi = Math.min(q, n - k);
        const par = (((k - 1 - q) % 2) + 2) % 2;
        const first = 2 * lo + k - 1 - q;
        const last = 2 * hi + k - 1 - q;
        const firstIdx = (first - par) / 2;
        const lastIdx = (last - par) / 2;
        let j = findFree(par, firstIdx);
        while (j <= lastIdx) {
            const cell = 2 * j + par;
            dist[cell] = moves;
            order.push(cell);
            take(cell);
            const after = j + 1;
            j = findFree(par, after);
        }
    }
    return dist;
}
