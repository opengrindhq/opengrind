function minimumTotal(triangle) {
    const best = triangle[triangle.length - 1].slice();
    for (let r = triangle.length - 2; r >= 0; r--) {
        for (let j = 0; j <= r; j++) {
            best[j] = triangle[r][j] + Math.min(best[j], best[j + 1]);
        }
    }
    return best[0];
}
