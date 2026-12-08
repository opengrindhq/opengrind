function numSubmat(mat) {
    const width = mat[0].length;
    const heights = new Array(width).fill(0);
    let total = 0;
    for (const row of mat) {
        for (let j = 0; j < width; j++) heights[j] = row[j] ? heights[j] + 1 : 0;
        const ways = new Array(width).fill(0);
        const stack = [];
        for (let j = 0; j < width; j++) {
            while (stack.length && heights[stack[stack.length - 1]] >= heights[j]) stack.pop();
            const prev = stack.length ? stack[stack.length - 1] : -1;
            ways[j] = (prev >= 0 ? ways[prev] : 0) + heights[j] * (j - prev);
            stack.push(j);
            total += ways[j];
        }
    }
    return total;
}
