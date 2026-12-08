function maxProfit(a, b, k) {
    const total = new Array(1024).fill(0);
    for (let i = 0; i < a.length; i++) total[a[i]] += b[i];
    let best = new Array(1024).fill(-1);
    best[0] = 0;
    for (let v = 0; v < 1024; v++) {
        if (v > k || total[v] === 0) continue;
        const next = best.slice();
        for (let o = 0; o <= k; o++) {
            if (best[o] < 0) continue;
            const t = o | v;
            if (t <= k) next[t] = Math.max(next[t], best[o] + total[v]);
        }
        best = next;
    }
    let ans = 0;
    for (let o = 0; o <= k; o++) ans = Math.max(ans, best[o]);
    return ans;
}
