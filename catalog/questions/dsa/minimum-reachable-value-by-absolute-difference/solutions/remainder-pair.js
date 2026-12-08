function minReachable(a, b) {
    if (b <= 0) return a;
    const r = a % b;
    return Math.min(r, b - r);
}
