function findFirst(heights, k, h) {
    const n = heights.length;
    for (let i = 0; i < n; i++) {
        const height = heights[i];
        if (height === h) return i;
    }
    return -1;
}
