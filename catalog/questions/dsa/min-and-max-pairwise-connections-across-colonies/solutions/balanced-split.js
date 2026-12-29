function minMaxConnections(m, n) {
    // Fewest: r colonies hold q + 1 houses, the other n - r hold q.
    const q = Math.floor(m / n), r = m % n;
    const lo = r * ((q + 1) * q / 2) + (n - r) * (q * (q - 1) / 2);
    // Most: n - 1 colonies hold one house, and one colony holds the rest.
    const big = m - n + 1;
    const hi = big * (big - 1) / 2;
    return [lo, hi];
}
