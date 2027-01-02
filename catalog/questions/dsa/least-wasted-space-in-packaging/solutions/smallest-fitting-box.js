/**
 * @param {number[]} packages
 * @param {number[][]} boxes
 * @return {number}
 */
function minWastedSpace(packages, boxes) {
    const MOD = 1000000007;
    const sorted = [...packages].sort((a, b) => a - b);
    const n = sorted.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + sorted[i];
    // Index of the first package larger than b.
    const firstGreater = (b) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (sorted[mid] <= b) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    };
    let found = false;
    let best = 0;
    for (const supplier of boxes) {
        const sizes = [...supplier].sort((a, b) => a - b);
        const largest = sizes[sizes.length - 1];
        if (largest < sorted[n - 1]) continue; // the largest package doesn't fit this supplier
        let waste = 0;
        let start = 0; // packages before this index already have a box
        for (const box of sizes) {
            // Packages above the last size and up to this one take this box, the smallest that fits them.
            const end = firstGreater(box);
            const count = end - start;
            const room = box * count;
            const packed = prefix[end] - prefix[start];
            const gap = room - packed;
            waste += gap;
            start = end;
        }
        best = found ? Math.min(best, waste) : waste;
        found = true;
    }
    if (!found) return -1;
    return best % MOD;
}
