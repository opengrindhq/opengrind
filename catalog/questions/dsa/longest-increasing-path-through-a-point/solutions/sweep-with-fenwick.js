/**
 * @param {number[][]} coordinates
 * @param {number} k
 * @return {number}
 */
function maxPathLength(coordinates, k) {
    const n = coordinates.length;
    const ys = [...new Set(coordinates.map((p) => p[1]))].sort((a, b) => a - b);
    const m = ys.length;
    const rank = coordinates.map((p) => lowerBound(ys, p[1]) + 1);
    const order = [...Array(n).keys()].sort((a, b) => coordinates[a][0] - coordinates[b][0]);
    const before = longestEnding(coordinates, order, rank, m);
    const mirror = rank.map((r) => m + 1 - r);
    const after = longestEnding(coordinates, [...order].reverse(), mirror, m);
    return before[k] + after[k] - 1;
}

function longestEnding(coordinates, sweep, keyRank, m) {
    const n = sweep.length;
    const tree = new Array(m + 1).fill(0);
    const best = new Array(n).fill(0);
    let start = 0;
    while (start < n) {
        let end = start;
        const x = coordinates[sweep[start]][0];
        while (end < n && coordinates[sweep[end]][0] === x) end++;
        for (let t = start; t < end; t++) {
            const p = sweep[t];
            const r = keyRank[p];
            let longest = 0;  // among the stored points with a smaller rank
            for (let i = r - 1; i > 0; i -= i & -i) longest = Math.max(longest, tree[i]);
            best[p] = longest + 1;
        }
        for (let t = start; t < end; t++) {
            const p = sweep[t];
            for (let i = keyRank[p]; i <= m; i += i & -i) tree[i] = Math.max(tree[i], best[p]);
        }
        start = end;
    }
    return best;
}

function lowerBound(sorted, value) {
    let lo = 0, hi = sorted.length;
    while (lo < hi) {
        const middle = (lo + hi) >> 1;
        if (sorted[middle] < value) {
            lo = middle + 1;
        } else {
            hi = middle;
        }
    }
    return lo;
}
