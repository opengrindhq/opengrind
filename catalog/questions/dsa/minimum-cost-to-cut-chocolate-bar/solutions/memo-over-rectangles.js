function minCutCost(n, m, k) {
    const memo = new Map();
    function cut(h, w, kk) {
        if (kk === 0 || kk === h * w) return 0;
        const key = h * 10000 + w * 100 + kk;
        if (memo.has(key)) return memo.get(key);
        let best = Infinity;
        for (let i = 1; i < h; i++) {
            const cost = w * w;
            for (let a = 0; a <= i * w; a++) {
                const b = kk - a;
                if (b < 0 || b > (h - i) * w) continue;
                best = Math.min(best, cost + cut(i, w, a) + cut(h - i, w, b));
            }
        }
        for (let j = 1; j < w; j++) {
            const cost = h * h;
            for (let a = 0; a <= h * j; a++) {
                const b = kk - a;
                if (b < 0 || b > h * (w - j)) continue;
                best = Math.min(best, cost + cut(h, j, a) + cut(h, w - j, b));
            }
        }
        memo.set(key, best);
        return best;
    }
    return cut(n, m, k);
}
