function minCostGoodCaption(caption) {
    const n = caption.length;
    if (n < 3) return "";
    const BIG = 1e15; // well below 2^53, so the sums stay exact
    const s = [];
    for (let i = 0; i < n; i++) s.push(caption.charCodeAt(i) - 97);
    // F[k][i * 26 + c]: cheapest finish of positions i..n-1 when position i-1 holds letter c
    // and its run has length k (3 stands for three or more).
    const F = [null, new Float64Array((n + 1) * 26), new Float64Array((n + 1) * 26), new Float64Array((n + 1) * 26)];
    for (let c = 0; c < 26; c++) {
        F[1][n * 26 + c] = BIG;
        F[2][n * 26 + c] = BIG;
        F[3][n * 26 + c] = 0;
    }
    const cost = new Array(26), start = new Array(26);
    for (let i = n - 1; i >= 0; i--) {
        for (let c = 0; c < 26; c++) {
            cost[c] = Math.abs(s[i] - c);
            start[c] = cost[c] + F[1][(i + 1) * 26 + c];
        }
        let i1 = 0;
        for (let c = 1; c < 26; c++) if (start[c] < start[i1]) i1 = c;
        const b1 = start[i1];
        let b2 = Infinity;
        for (let c = 0; c < 26; c++) if (c !== i1 && start[c] < b2) b2 = start[c];
        for (let c = 0; c < 26; c++) {
            const at = i * 26 + c, next = (i + 1) * 26 + c;
            F[1][at] = cost[c] + F[2][next];
            F[2][at] = cost[c] + F[3][next];
            const other = c === i1 ? b2 : b1;
            F[3][at] = Math.min(cost[c] + F[3][next], other);
        }
    }
    let best = Infinity;
    for (let d = 0; d < 26; d++) best = Math.min(best, Math.abs(s[0] - d) + F[1][26 + d]);
    if (best >= BIG) return "";
    const out = [];
    let prev = -1, prevRun = 0, value = best;
    for (let i = 0; i < n; i++) {
        for (let d = 0; d < 26; d++) {
            const c0 = Math.abs(s[i] - d);
            let total, run;
            if (prev < 0) {
                total = c0 + F[1][(i + 1) * 26 + d];
                run = 1;
            } else if (d === prev) {
                run = Math.min(prevRun + 1, 3);
                total = c0 + F[run][(i + 1) * 26 + d];
            } else if (prevRun === 3) {
                total = c0 + F[1][(i + 1) * 26 + d];
                run = 1;
            } else {
                continue;
            }
            if (total === value) {
                out.push(String.fromCharCode(97 + d));
                prev = d;
                prevRun = run;
                value = total - c0;
                break;
            }
        }
    }
    return out.join("");
}
