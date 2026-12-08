function maxSideLength(mat, threshold) {
    const m = mat.length, n = mat[0].length;
    const prefix = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            prefix[i + 1][j + 1] = mat[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j];
        }
    }
    const fits = (side) => {
        for (let top = 0; top + side <= m; top++) {
            for (let left = 0; left + side <= n; left++) {
                const bottom = top + side, right = left + side;
                const total = prefix[bottom][right] - prefix[top][right] - prefix[bottom][left] + prefix[top][left];
                if (total <= threshold) return true;
            }
        }
        return false;
    };
    let low = 0, high = Math.min(m, n);
    while (low < high) {
        const mid = Math.floor((low + high + 1) / 2);
        if (fits(mid)) low = mid;
        else high = mid - 1;
    }
    return low;
}
