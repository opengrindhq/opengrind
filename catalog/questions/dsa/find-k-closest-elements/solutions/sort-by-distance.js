function findClosestElements(arr, k, x) {
    const pairs = [];
    for (const value of arr) {
        const gap = Math.abs(value - x);
        pairs.push([gap, value]);
    }
    // Nearest first. On a tie the smaller value comes first.
    const byDistance = [...pairs].sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const nearest = byDistance.slice(0, k).map(([gap, value]) => value);
    return nearest.sort((a, b) => a - b);
}
