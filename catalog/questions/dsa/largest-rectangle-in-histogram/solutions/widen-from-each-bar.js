function largestRectangleArea(heights) {
    const n = heights.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        let shortest = heights[start];
        for (let end = start; end < n; end++) {
            shortest = Math.min(shortest, heights[end]);
            const width = end - start + 1;
            const area = shortest * width;
            best = Math.max(best, area);
        }
    }
    return best;
}
