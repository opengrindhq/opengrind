function countPairsByDistance(n, x, y) {
    const counts = new Array(n).fill(0);
    for (let a = 1; a < n; a++) {
        for (let b = a + 1; b <= n; b++) {
            const walk = b - a;
            // The extra street can be crossed from either end.
            const aToX = Math.abs(a - x), yToB = Math.abs(y - b);
            const aToY = Math.abs(a - y), xToB = Math.abs(x - b);
            const xFirst = aToX + 1 + yToB;
            const yFirst = aToY + 1 + xToB;
            const steps = Math.min(walk, xFirst, yFirst);
            // The pair counts twice, once for each order of the two houses.
            counts[steps - 1] += 2;
        }
    }
    return counts;
}
