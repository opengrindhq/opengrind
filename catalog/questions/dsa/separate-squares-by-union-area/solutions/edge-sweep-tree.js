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
    // cnt[v] counts the squares that cover v's span as a whole.
    const full = new Array(2 * size).fill(0);
    const cov = new Array(2 * size).fill(0);
    const cnt = new Array(2 * size).fill(0);
    for (let i = 0; i < leaves; i++) full[size + i] = xs[i + 1] - xs[i];
    for (let v = size - 1; v >= 1; v--) full[v] = full[2 * v] + full[2 * v + 1];

    const refresh = (v) => {
        if (cnt[v] > 0) {
            cov[v] = full[v];
        } else if (v >= size) {
            cov[v] = 0;
        } else {
            cov[v] = cov[2 * v] + cov[2 * v + 1];
        }
    };

    // Add delta to the gaps lo .. hi-1, then refresh every node whose covered width may have changed.
    const change = (lo, hi, delta) => {
        let left = lo + size, right = hi + size;
        const first = left, last = right;
        while (left < right) {
            if (left & 1) {
                cnt[left] += delta;
                refresh(left);
                left++;
            }
            if (right & 1) {
                right--;
                cnt[right] += delta;
                refresh(right);
            }
            left >>= 1;
            right >>= 1;
        }
        for (let v = first >> 1; v >= 1; v >>= 1) refresh(v);
        for (let v = (last - 1) >> 1; v >= 1; v >>= 1) refresh(v);
    };

    // Sweep the square edges from the bottom up. Between two edge heights the covered width is constant.
    const events = [];
    for (const [x, y, side] of squares) {
        const lo = index.get(x), hi = index.get(x + side);
        events.push([y, 1, lo, hi], [y + side, -1, lo, hi]);
    }
    events.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2] || a[3] - b[3]);

    // Each slab is [bottom, top, covered width].
    const slabs = [];
    let i = 0;
    while (i < events.length) {
        const y = events[i][0];
        while (i < events.length && events[i][0] === y) {
            change(events[i][2], events[i][3], events[i][1]);
            i++;
        }
        if (i < events.length) slabs.push([y, events[i][0], cov[1]]);
    }
    const total = slabs.reduce((acc, [bottom, top, width]) => acc + width * (top - bottom), 0);
    let below = 0;
    for (const [bottom, top, width] of slabs) {
        const area = width * (top - bottom);
        if (2 * (below + area) >= total) {
            return bottom + (total - 2 * below) / (2 * width);
        }
        below += area;
    }
    return slabs[slabs.length - 1][1];
}
