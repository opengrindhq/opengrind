function findFirst(heights, k, h) {
    let i = 0;
    while (i < heights.length) {
        const gap = Math.abs(heights[i] - h);
        if (gap === 0) return i;
        // Reaching h takes at least ceil(gap / k) steps, so the positions in between can't hold it.
        i += Math.ceil(gap / k);
    }
    return -1;
}
