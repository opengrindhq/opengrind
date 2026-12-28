/**
 * @param {number[][]} squares
 * @return {number}
 */
function separateSquares(squares) {
    // Cut the plane at every bottom and top edge. No square starts or ends inside a band between two cuts.
    const edges = new Set();
    for (const [, y, side] of squares) {
        edges.add(y);
        edges.add(y + side);
    }
    const heights = [...edges].sort((p, q) => p - q);
    const bands = []; // [bottom, top, covered width]
    let total = 0;
    for (let i = 0; i + 1 < heights.length; i++) {
        const bottom = heights[i], top = heights[i + 1];
        const spans = [];
        for (const [x, y, side] of squares) {
            if (y <= bottom && top <= y + side) spans.push([x, x + side]);
        }
        spans.sort((p, q) => p[0] - q[0]);
        // Join the spans that overlap or touch into blocks, and add up the blocks' widths.
        let width = 0;
        let start = null, end = null;
        for (const [left, right] of spans) {
            if (end === null || left > end) {
                if (end !== null) width += end - start;
                start = left;
                end = right;
            } else {
                end = Math.max(end, right);
            }
        }
        if (end !== null) width += end - start;
        const tall = top - bottom;
        const area = width * tall;
        total += area;
        bands.push([bottom, top, width]);
    }
    // Climb the bands until half of the covered area is below, then solve inside that band.
    const half = total / 2;
    let below = 0;
    for (const [low, high, covered] of bands) {
        const gain = covered * (high - low);
        if (below + gain >= half) {
            const missing = half - below;
            const height = low + missing / covered;
            return height;
        }
        below += gain;
    }
    return heights[heights.length - 1];
}
