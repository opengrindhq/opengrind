function countStrings(n, r, b, g) {
    // c[i][j]: ways to choose j places out of i.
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
        const placeRed = c[n][red]; // ways to choose the places for R
        for (let blue = b; blue <= n - red - g; blue++) {
            const green = n - red - blue; // G takes every place still open
            const placeBlue = c[blue + green][blue]; // ways to choose B's places from those left
            const orders = placeRed * placeBlue;
            total += orders;
        }
    }
    return total;
}
