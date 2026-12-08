function countStrings(n, r, b, g) {
    const c = [];
    for (let i = 0; i <= n; i++) {
        c.push(new Array(n + 1).fill(0));
        c[i][0] = 1;
        for (let j = 1; j <= i; j++) {
            c[i][j] = c[i - 1][j - 1] + c[i - 1][j];
        }
    }
    let total = 0;
    for (let red = r; red <= n - b - g; red++) {
        for (let blue = b; blue <= n - red - g; blue++) {
            total += c[n][red] * c[n - red][blue];
        }
    }
    return total;
}
