function maxScore(points, m) {
    const n = points.length;
    const NEG = -Infinity;
    const cap = m + 1;
    let top = 0;
    for (const p of points) top = Math.max(top, p);
    // Division of integers up to about 10^15 can round in floating point, so correct the quotient exactly.
    const ceilDiv = (a, b) => {
        let q = Math.floor(a / b);
        while (q * b < a) q++;
        while ((q - 1) * b >= a) q--;
        return q;
    };
    const feasible = (target) => {
        // visits each cell needs, then the bounces still needed per cell
        const need = new Array(n), wgt = new Array(n);
        for (let i = 0; i < n; i++) need[i] = Math.min(cap, ceilDiv(target, points[i]));
        for (let i = 0; i < n; i++) wgt[i] = need[i] > 2 ? need[i] - 2 : 0;
        wgt[n - 1] = need[n - 1] > 1 ? need[n - 1] - 1 : 0;
        // su[i]: heaviest independent set on [i, n-1] with cell i not chosen; sc[i]: with it chosen.
        const su = new Array(n + 1).fill(0), sc = new Array(n + 1).fill(NEG);
        let nu = 0, nc = NEG;
        for (let i = n - 1; i >= 0; i--) {
            const newU = Math.max(nu, nc);
            const newC = wgt[i] + nu;
            nu = newU;
            nc = newC;
            su[i] = nu;
            sc[i] = nc;
        }
        // pu, pc: the same for the prefix [0, e-1] with the weights need - 1
        let pu = 0, pc = NEG;
        const base = 2 * n - 1;
        for (let e = 0; e < n; e++) {
            const mw = Math.max(pu + Math.max(su[e], sc[e]), pc + su[e]);
            if (base - e + 2 * mw <= m) return true;
            const v = need[e];
            const ae = v > 1 ? v - 1 : 0;
            const newU = Math.max(pu, pc);
            const newC = pu + ae;
            pu = newU;
            pc = newC;
        }
        return false;
    };
    let lo = 0, hi = Math.floor((m * top) / n) + 2;
    while (hi - lo > 1) {
        const mid = Math.floor((lo + hi) / 2);
        if (feasible(mid)) lo = mid;
        else hi = mid;
    }
    return lo;
}
