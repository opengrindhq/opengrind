/**
 * @param {number} n
 * @param {number[][]} conflictingPairs
 * @return {number}
 */
function maxSubarrays(n, conflictingPairs) {
    const p = conflictingPairs.length;
    let best = 0;
    for (let skip = 0; skip < p; skip++) {
        // With end r, the starts 1 to blocked[r] are blocked.
        const blocked = new Array(n + 1).fill(0);
        for (let idx = 0; idx < p; idx++) {
            if (idx === skip) continue;
            const [a, b] = conflictingPairs[idx];
            blocked[Math.max(a, b)] = Math.max(blocked[Math.max(a, b)], Math.min(a, b));
        }
        let total = 0;
        for (let r = 1; r <= n; r++) {
            // A pair complete at an earlier end is still complete at this one.
            blocked[r] = Math.max(blocked[r], blocked[r - 1]);
            total += r - blocked[r];
        }
        best = Math.max(best, total);
    }
    return best;
}
