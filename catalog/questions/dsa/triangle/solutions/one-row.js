function minimumTotal(triangle) {
    const best = triangle[triangle.length - 1].slice();  // the bottom row: each number is its own total
    for (let r = triangle.length - 2; r >= 0; r--) {
        for (let j = 0; j <= r; j++) {
            const number = triangle[r][j];
            const below = best[j];  // not yet written this pass: the total straight below
            const right = best[j + 1];  // not yet written either: the total below and to the right
            const smaller = Math.min(below, right);
            best[j] = number + smaller;
        }
    }
    return best[0];
}
