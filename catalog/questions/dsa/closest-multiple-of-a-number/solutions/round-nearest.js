function closestMultiple(n, m) {
    const lo = Math.floor(n / m) * m;
    const hi = lo + m;
    if (n - lo <= hi - n) return lo;
    return hi;
}
