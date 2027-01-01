function closestMultiple(n, m) {
    const q = Math.floor(n / m); // rounds down, for a negative n too
    const lo = q * m;
    const hi = lo + m;
    const gapDown = n - lo;
    const gapUp = hi - n;
    if (gapDown <= gapUp) return lo;
    return hi;
}
