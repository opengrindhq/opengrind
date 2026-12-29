function minJumpCost(a, b, k) {
    const LIMIT = Math.max(...a); // nobody asks about a greater height
    const INF = 1e18;
    const size = 4 * (LIMIT + 1);
    // Box 1 covers heights 0 to LIMIT. Boxes 2 * node and 2 * node + 1 cover its two halves.
    // Each box keeps one line, slope * x + icept.
    const slope = new Array(size).fill(0);
    const icept = new Array(size).fill(INF);

    function addLine(m, c) {
        let node = 1, lo = 0, hi = LIMIT;
        while (true) {
            const mid = Math.floor((lo + hi) / 2);
            const held = slope[node] * mid + icept[node];
            const fresh = m * mid + c;
            if (fresh < held) {
                [m, slope[node]] = [slope[node], m];
                [c, icept[node]] = [icept[node], c];
            }
            // m, c is now the line that lost at mid. It can still win on one side only.
            if (lo === hi) return;
            const winsLeft = m * lo + c < slope[node] * lo + icept[node];
            const winsRight = m * hi + c < slope[node] * hi + icept[node];
            if (winsLeft) {
                node = 2 * node;
                hi = mid;
            } else if (winsRight) {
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
    for (let jump = 1; jump <= k; jump++) {
        slope.fill(0);
        icept.fill(INF);
        const nxt = best.slice();
        for (let j = 0; j < n; j++) {
            const height = a[j];
            if (j > 0) {
                const lowest = lowestAt(height);
                if (lowest < INF) {
                    const cost = lowest + height * height + b[j];
                    nxt[j] = Math.min(nxt[j], cost);
                }
            }
            if (best[j] < INF) addLine(-2 * height, best[j] + height * height);
        }
        best = nxt;
    }
    return best[n - 1];
}
