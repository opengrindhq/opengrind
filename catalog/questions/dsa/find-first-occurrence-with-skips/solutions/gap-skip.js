function findFirst(heights, k, h) {
    const n = heights.length;
    let i = 0;
    while (i < n) {
        const height = heights[i];
        const gap = Math.abs(height - h);
        if (gap === 0) return i;
        // Closing the gap takes at least this many moves (gap / k, rounded up),
        // so the positions in between can't hold h.
        const jump = Math.ceil(gap / k);
        i += jump;
    }
    return -1;
}
