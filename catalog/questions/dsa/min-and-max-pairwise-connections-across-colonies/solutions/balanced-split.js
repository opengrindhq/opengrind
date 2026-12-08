function minMaxConnections(m, n) {
    const q = Math.floor(m / n), r = m % n;
    const lo = r * ((q + 1) * q / 2) + (n - r) * (q * (q - 1) / 2);
    const big = m - n + 1;
    const hi = big * (big - 1) / 2;
    return [lo, hi];
}
