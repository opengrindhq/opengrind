function canWin(n, edges, start) {
    const adj = new Array(n).fill(0);
    for (const [a, b] of edges) {
        adj[a] |= 1 << b;
        adj[b] |= 1 << a;
    }
    const full = (1 << n) - 1;
    const memo = new Map();
    const bitCount = (x) => {
        let count = 0;
        while (x) {
            count += x & 1;
            x >>= 1;
        }
        return count;
    };

    function value(mine, theirs, turn, passed) {
        const key = mine | (theirs << 10) | (turn << 20) | ((passed ? 1 : 0) << 21);
        if (memo.has(key)) return memo.get(key);
        const freeNodes = full & ~(mine | theirs);
        const own = turn === 0 ? mine : theirs;
        let reach = 0;
        for (let i = 0; i < n; i++) {
            if ((own >> i) & 1) reach |= adj[i];
        }
        const moves = reach & freeNodes;
        let result;
        if (freeNodes === 0 || (moves === 0 && passed)) {
            result = bitCount(mine) - bitCount(theirs);
        } else if (moves === 0) {
            result = value(mine, theirs, 1 - turn, true);
        } else {
            result = turn === 0 ? -1000 : 1000;
            for (let i = 0; i < n; i++) {
                if (((moves >> i) & 1) === 0) continue;
                const v = turn === 0
                    ? value(mine | (1 << i), theirs, 1, false)
                    : value(mine, theirs | (1 << i), 0, false);
                result = turn === 0 ? Math.max(result, v) : Math.min(result, v);
            }
        }
        memo.set(key, result);
        return result;
    }

    let best = -1000;
    for (let v = 0; v < n; v++) {
        if (v === start) continue;
        best = Math.max(best, value(1 << v, 1 << start, 1, false));
    }
    return best > 0;
}
