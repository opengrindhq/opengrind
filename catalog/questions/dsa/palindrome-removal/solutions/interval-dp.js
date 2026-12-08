function minMoves(arr) {
    const n = arr.length;
    const INF = 1000000000;
    const f = [], s = [], u = [], p = [];
    for (let i = 0; i < n; i++) {
        f.push(new Array(n).fill(0));
        s.push(new Array(n).fill(0));
        u.push(new Array(n).fill(INF));
        p.push(new Array(n).fill(INF));
    }
    const clear = (a, b) => (a > b ? 0 : f[a][b]);
    for (let len = 1; len <= n; len++) {
        for (let i = 0; i + len - 1 < n; i++) {
            const j = i + len - 1;
            if (i < j) {
                let best = clear(i + 1, j - 1);
                for (let k = i + 1; k < j; k++) best = Math.min(best, clear(i + 1, k - 1) + u[k][j]);
                s[i][j] = best;
            }
            let best = INF;
            for (let l = i; l < j; l++) {
                if (arr[l] === arr[i]) best = Math.min(best, s[i][l] + clear(l + 1, j - 1));
            }
            u[i][j] = best;
            if (i === j) p[i][j] = 1;
            else if (arr[i] === arr[j]) p[i][j] = 1 + s[i][j];
            best = INF;
            for (let k = i; k <= j; k++) best = Math.min(best, p[i][k] + clear(k + 1, j));
            f[i][j] = best;
        }
    }
    return f[0][n - 1];
}
