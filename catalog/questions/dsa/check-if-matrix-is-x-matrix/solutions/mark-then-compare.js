function checkXMatrix(grid) {
    const n = grid.length;
    // marked holds 1 where the X needs a non-zero value, and 0 where it needs a zero.
    const marked = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) {
        const mirror = n - 1 - i;
        marked[i][i] = 1;
        marked[i][mirror] = 1;
    }
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const filled = grid[i][j] !== 0 ? 1 : 0;
            const wanted = marked[i][j];
            if (filled !== wanted) return false;
        }
    }
    return true;
}
