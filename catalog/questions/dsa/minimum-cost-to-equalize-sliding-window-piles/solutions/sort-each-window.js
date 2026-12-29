function minCostWindows(heights, k) {
    const result = [];
    const middle = Math.floor((k - 1) / 2);
    for (let start = 0; start + k <= heights.length; start++) {
        const window = heights.slice(start, start + k).sort((a, b) => a - b);
        const level = window[middle];
        let cost = 0;
        for (const height of window) {
            cost += Math.abs(height - level);
        }
        result.push(cost);
    }
    return result;
}
