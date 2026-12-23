function kClosest(points, k) {
    const ranked = [...points].sort((a, b) => a[0] * a[0] + a[1] * a[1] - (b[0] * b[0] + b[1] * b[1]));
    return ranked.slice(0, k);
}
