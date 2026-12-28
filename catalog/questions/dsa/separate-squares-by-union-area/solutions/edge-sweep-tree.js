/**
 * @param {number[][]} squares
 * @return {number}
 */
function separateSquares(squares) {
    // Compress the x coordinates; the leaves are the gaps between neighbouring ones.
    const sorted = [];
    for (const [x, , side] of squares) {
        sorted.push(x, x + side);
    }
    sorted.sort((a, b) => a - b);
    const xs = sorted.filter((v, i) => i === 0 || v !== sorted[i - 1]);
    const index = new Map(xs.map((v, i) => [v, i]));
    const leaves = xs.length - 1;
    let size = 1;
    while (size < leaves) size *= 2;
    // full[v] is the width of node v's span; cov[v] is how much of it the union covers;
    // cnt[v] counts the squares put on node v itself; each covers its whole span.
    const full = new Array(2 * size).fill(0);
    const cov = new Array(2 * size).fill(0);
    const cnt = new Array(2 * size).fill(0);
    for (let i = 0; i < leaves; i++) full[size + i] = xs[i + 1] - xs[i];
    for (let v = size - 1; v >= 1; v--) full[v] = full[2 * v] + full[2 * v + 1];

    const redo = (v) => {
        if (cnt[v] > 0) {
            cov[v] = full[v];
        } else if (v >= size) {
            cov[v] = 0;
        } else {
            cov[v] = cov[2 * v] + cov[2 * v + 1];
        }
    };

    // Add delta to the gaps lo .. hi-1, then redo every node whose covered width may have changed.
    const change = (lo, hi, delta) => {
        let left = lo + size, right = hi + size;
        while (left < right) {
            if (left & 1) {
                cnt[left] += delta;
                redo(left);
                left++;
            }
            if (right & 1) {
                right--;
                cnt[right] += delta;
                redo(right);
            }
            left >>= 1;
            right >>= 1;
        }
        for (let v = (lo + size) >> 1; v >= 1; v >>= 1) redo(v);
        for (let v = (hi + size - 1) >> 1; v >= 1; v >>= 1) redo(v);
    };

    // Each event is [height, +1 for a bottom edge or -1 for a top edge, first gap, gap after the last].
    const events = [];
    for (const [x, y, side] of squares) {
        const lo = index.get(x), hi = index.get(x + side);
        events.push([y, 1, lo, hi], [y + side, -1, lo, hi]);
    }
    events.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2] || a[3] - b[3]);

    // Sweep a line up through the edges. Between two edge heights the covered width stays the same.
    const bands = []; // [bottom, top, covered width]
    let total = 0;
    let i = 0;
    while (i < events.length) {
        const bottom = events[i][0];
        while (i < events.length && events[i][0] === bottom) {
            const [, delta, lo, hi] = events[i];
            change(lo, hi, delta);
            i++;
        }
        if (i < events.length) {
            const top = events[i][0];
            const width = cov[1];
            total += width * (top - bottom);
            bands.push([bottom, top, width]);
        }
    }

    // Climb the bands until half of the covered area is below, then solve inside that band.
    const half = total / 2;
    let below = 0;
    for (const [low, high, covered] of bands) {
        const gain = covered * (high - low);
        if (below + gain >= half) {
            return low + (half - below) / covered;
        }
        below += gain;
    }
    return bands[bands.length - 1][1];
}
