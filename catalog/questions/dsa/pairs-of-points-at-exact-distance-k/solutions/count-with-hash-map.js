function countPairs(coordinates, k) {
    const counts = new Map();
    let total = 0;
    for (const [x, y] of coordinates) {
        for (let a = 0; a <= k; a++) {
            // 2^20 scales the x part, so each point maps to one number key.
            total += counts.get((x ^ a) * 1048576 + (y ^ (k - a))) || 0;
        }
        const key = x * 1048576 + y;
        counts.set(key, (counts.get(key) || 0) + 1);
    }
    return total;
}
