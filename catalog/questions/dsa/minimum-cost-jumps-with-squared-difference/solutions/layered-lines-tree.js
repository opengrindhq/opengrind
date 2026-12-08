function minJumpCost(a, b, k) {
    const LIMIT = 10000;
    const INF = 1e18;
    const size = 4 * (LIMIT + 1);
    const slope = new Array(size).fill(0);
    const icept = new Array(size).fill(INF);

    function addLine(m, c) {
        let node = 1, lo = 0, hi = LIMIT;
        while (true) {
            const mid = Math.floor((lo + hi) / 2);
            if (m * mid + c < slope[node] * mid + icept[node]) {
                [m, slope[node]] = [slope[node], m];
                [c, icept[node]] = [icept[node], c];
            }
            if (lo === hi) return;
            if (m * lo + c < slope[node] * lo + icept[node]) {
                node = 2 * node;
                hi = mid;
            } else if (m * hi + c < slope[node] * hi + icept[node]) {
                node = 2 * node + 1;
                lo = mid + 1;
            } else {
                return;
            }
        }
    }

    function lowestAt(x) {
        let node = 1, lo = 0, hi = LIMIT;
        let res = INF;
        while (true) {
            res = Math.min(res, slope[node] * x + icept[node]);
            if (lo === hi) return res;
            const mid = Math.floor((lo + hi) / 2);
            if (x <= mid) {
                node = 2 * node;
                hi = mid;
            } else {
                node = 2 * node + 1;
                lo = mid + 1;
            }
        }
    }

    const n = a.length;
    let best = new Array(n).fill(INF);
    best[0] = 0;
    for (let t = 0; t < k; t++) {
        slope.fill(0);
        icept.fill(INF);
        const nxt = best.slice();
        for (let j = 0; j < n; j++) {
            if (j > 0) {
                const q = lowestAt(a[j]);
                if (q < INF) nxt[j] = Math.min(nxt[j], q + a[j] * a[j] + b[j]);
            }
            if (best[j] < INF) addLine(-2 * a[j], best[j] + a[j] * a[j]);
        }
        best = nxt;
    }
    return best[n - 1];
}
