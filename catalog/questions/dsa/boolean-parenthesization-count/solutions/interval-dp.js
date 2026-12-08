function countTrue(exp) {
    const M = 1000000007n;
    const n = (exp.length + 1) / 2;
    const T = [], F = [];
    for (let i = 0; i < n; i++) {
        T.push(new Array(n).fill(0n));
        F.push(new Array(n).fill(0n));
        if (exp[2 * i] === 'T') T[i][i] = 1n; else F[i][i] = 1n;
    }
    for (let len = 2; len <= n; len++) {
        for (let i = 0; i + len - 1 < n; i++) {
            const j = i + len - 1;
            for (let k = i; k < j; k++) {
                const lt = T[i][k], lf = F[i][k], rt = T[k + 1][j], rf = F[k + 1][j];
                const total = (lt + lf) * (rt + rf) % M;
                const op = exp[2 * k + 1];
                let t;
                if (op === '&') t = lt * rt % M;
                else if (op === '|') t = (total - lf * rf % M + M) % M;
                else t = (lt * rf + lf * rt) % M;
                T[i][j] = (T[i][j] + t) % M;
                F[i][j] = (F[i][j] + total - t + M) % M;
            }
        }
    }
    return Number(T[0][n - 1]);
}
