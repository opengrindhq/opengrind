function numSubmat(mat) {
    const m = mat.length, n = mat[0].length;
    // ones[i][j]: how many 1s lie above row i and left of column j.
    const ones = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            ones[i + 1][j + 1] = mat[i][j] + ones[i][j + 1] + ones[i + 1][j] - ones[i][j];
        }
    }
    let total = 0;
    for (let top = 0; top < m; top++) {
        for (let bottom = top; bottom < m; bottom++) {
            const above = ones[top], below = ones[bottom + 1];
            const tall = bottom - top + 1;
            let found = 0; // all-ones rectangles covering exactly the rows from top to bottom
            for (let left = 0; left < n; left++) {
                for (let right = left; right < n; right++) {
                    // The 1s inside a rectangle are four lookups. It is full when they equal its area.
                    const inside = below[right + 1] - above[right + 1] - below[left] + above[left];
                    if (inside === tall * (right - left + 1)) found++;
                }
            }
            total += found;
        }
    }
    return total;
}
