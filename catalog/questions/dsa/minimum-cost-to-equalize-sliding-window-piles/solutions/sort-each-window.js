function minCostWindows(heights, k) {
    const result = [];
    const middle = Math.floor((k - 1) / 2);
    for (let start = 0; start + k <= heights.length; start++) {
        const window = heights.slice(start, start + k).sort((a, b) => a - b);
        const level = window[middle];
        const moves = window.map((height) => Math.abs(height - level));
        const cost = moves.reduce((sum, move) => sum + move, 0);
        result.push(cost);
    }
    return result;
}
