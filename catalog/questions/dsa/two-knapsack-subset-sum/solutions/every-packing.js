function maxPackedWeight(arr, w1, w2) {
    // Each entry is one packing: weight in the first knapsack, weight in the second.
    const packings = [[0, 0]];
    let best = 0;
    for (const x of arr) {
        // Leaving x out keeps every packing on the list. Packing x adds new ones at the end.
        const count = packings.length;
        for (let i = 0; i < count; i++) {
            const [a, b] = packings[i];
            if (a + x <= w1) {
                packings.push([a + x, b]);
                best = Math.max(best, a + b + x);
            }
            if (b + x <= w2) {
                packings.push([a, b + x]);
                best = Math.max(best, a + b + x);
            }
        }
    }
    return best;
}
