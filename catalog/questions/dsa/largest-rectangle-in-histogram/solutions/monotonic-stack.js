function largestRectangleArea(heights) {
    const n = heights.length;
    const stack = []; // [start, height] of rectangles still open; heights rise from bottom to top
    let best = 0;
    for (let i = 0; i <= n; i++) {
        const h = i === n ? 0 : heights[i]; // the extra zero-height bar empties the stack
        let start = i;
        while (stack.length > 0 && stack[stack.length - 1][1] >= h) {
            const top = stack.pop();
            start = top[0];
            const height = top[1];
            const width = i - start;
            const area = height * width;
            best = Math.max(best, area);
        }
        stack.push([start, h]); // h fits as far back as the last rectangle it closed
    }
    return best;
}
