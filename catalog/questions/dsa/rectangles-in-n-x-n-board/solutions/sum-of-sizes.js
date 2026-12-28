const MOD = 1000000007;

function countNonSquareRectangles(n) {
    let total = 0;
    for (let h = 1; h <= n; h++) {
        for (let w = 1; w <= n; w++) {
            if (h !== w) {
                const down = n - h + 1;
                const across = n - w + 1;
                const places = down * across;
                // Reduced at every step, because a plain number is exact only up to about 9 * 10^15.
                total = (total + places) % MOD;
            }
        }
    }
    return total;
}
