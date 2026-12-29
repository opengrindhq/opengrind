function minMaxSpread(photos, k) {
    const a = [...photos].sort((x, y) => x - y);
    const n = a.length;
    // best[j]: the smallest error when the first j sorted photos are split. Infinity while they are too few for a group.
    const best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    for (let i = k; i <= n; i++) {
        const newest = a[i - 1]; // the last photo of the last group
        const last = i - k; // the latest start that leaves k photos in the last group
        for (let j = 0; j <= last; j++) {
            if (best[j] < Infinity) {
                const spread = newest - a[j]; // the error of the last group, if it starts at photo j
                const score = Math.max(best[j], spread); // the error of the whole split
                best[i] = Math.min(best[i], score);
            }
        }
    }
    return best[n];
}
