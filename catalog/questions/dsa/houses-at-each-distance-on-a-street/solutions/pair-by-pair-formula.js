function countPairsByDistance(n, x, y) {
    const counts = new Array(n).fill(0);
    for (let a = 1; a <= n; a++) {
        for (let b = a + 1; b <= n; b++) {
            const walk = b - a;
            const cross = Math.min(Math.abs(a - x) + 1 + Math.abs(b - y), Math.abs(a - y) + 1 + Math.abs(b - x));
            counts[Math.min(walk, cross) - 1] += 2;
        }
    }
    return counts;
}
