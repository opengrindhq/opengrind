function largestRectangleArea(heights) {
    const n = heights.length;
    const stack = []; // [start index, height]
    let best = 0;
    for (let i = 0; i <= n; i++) {
        const h = i === n ? 0 : heights[i];
        let start = i;
        while (stack.length > 0 && stack[stack.length - 1][1] >= h) {
            const [s, top] = stack.pop();
            best = Math.max(best, top * (i - s));
            start = s;
        }
        stack.push([start, h]);
    }
    return best;
}
