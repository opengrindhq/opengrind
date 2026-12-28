/**
 * @param {number[][]} squares
 * @return {number}
 */
function separateSquares(squares) {
    // The width the line cuts through changes only at the bottom and top edges of the squares.
    let total = 0;
    const widthChange = new Map();
    for (const [, bottom, side] of squares) {
        const top = bottom + side;
        total += side * side;
        widthChange.set(bottom, (widthChange.get(bottom) || 0) + side);
        widthChange.set(top, (widthChange.get(top) || 0) - side);
    }
    const heights = [...widthChange.keys()].sort((a, b) => a - b);
    const half = total / 2;
    let width = 0, below = 0;
    for (let i = 0; i + 1 < heights.length; i++) {
        const low = heights[i], high = heights[i + 1];
        const change = widthChange.get(low);
        width += change;
        const tall = high - low;
        const gain = width * tall;
        if (below + gain >= half) {
            // Half is reached inside this stretch, where the area grows by `width` for each unit up.
            const missing = half - below;
            const climb = missing / width;
            const line = low + climb;
            return line;
        }
        below += gain;
    }
    return heights[heights.length - 1];
}
