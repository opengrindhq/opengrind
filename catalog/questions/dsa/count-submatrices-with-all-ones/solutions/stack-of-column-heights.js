function numSubmat(mat) {
    const width = mat[0].length;
    const heights = new Array(width).fill(0);
    let total = 0;
    for (const row of mat) {
        for (let col = 0; col < width; col++) heights[col] = row[col] ? heights[col] + 1 : 0;
        // ways[j]: all-ones rectangles with their bottom edge on this row and their right edge at column j.
        const ways = new Array(width).fill(0);
        const stack = [];
        for (let j = 0; j < width; j++) {
            const height = heights[j];
            while (stack.length && heights[stack[stack.length - 1]] >= height) stack.pop();
            const prev = stack.length ? stack[stack.length - 1] : -1; // the nearest shorter column on the left
            const carried = prev >= 0 ? ways[prev] : 0; // rectangles that reach back over prev
            const wide = j - prev;
            const fresh = height * wide; // rectangles that start after prev
            ways[j] = carried + fresh;
            stack.push(j);
            total += ways[j];
        }
    }
    return total;
}
