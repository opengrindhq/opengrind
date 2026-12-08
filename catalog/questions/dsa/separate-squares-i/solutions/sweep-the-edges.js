/**
 * @param {number[][]} squares
 * @return {number}
 */
function separateSquares(squares) {
    const widthChange = new Map();
    let total = 0;
    for (const [, y, side] of squares) {
        total += side * side;
        widthChange.set(y, (widthChange.get(y) || 0) + side);
        widthChange.set(y + side, (widthChange.get(y + side) || 0) - side);
    }
    const heights = [...widthChange.keys()].sort((a, b) => a - b);
    let width = 0, below = 0;
    for (let i = 0; i + 1 < heights.length; i++) {
        const y = heights[i];
        width += widthChange.get(y);
        const gain = width * (heights[i + 1] - y);
        if (2 * (below + gain) >= total) return y + (total - 2 * below) / (2 * width);
        below += gain;
    }
    return heights[heights.length - 1];
}
