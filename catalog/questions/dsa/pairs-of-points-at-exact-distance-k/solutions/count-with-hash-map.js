function countPairs(coordinates, k) {
    const counts = new Map();
    let total = 0;
    for (const [x, y] of coordinates) {
        for (let a = 0; a <= k; a++) {
            // The x part of the distance is a, so the y part is b. Only one spot is that far away.
            const b = k - a;
            const partnerX = x ^ a;
            const partnerY = y ^ b;
            // 2^20 scales the x part, so each spot maps to one number key.
            const found = counts.get(partnerX * 1048576 + partnerY) || 0;
            total += found;
        }
        // Record the point after its lookups.
        const key = x * 1048576 + y;
        counts.set(key, (counts.get(key) || 0) + 1);
    }
    return total;
}
