/**
 * @param {number} n
 * @param {number[][]} conflictingPairs
 * @return {number}
 */
function maxSubarrays(n, conflictingPairs) {
    const p = conflictingPairs.length;
    const byRight = Array.from({ length: n + 1 }, () => []);
    for (let i = 0; i < p; i++) {
        const [a, b] = conflictingPairs[i];
        byRight[Math.max(a, b)].push([Math.min(a, b), i]);
    }
    let top = 0, second = 0, owner = -1;
    let base = 0;
    const gain = new Array(p).fill(0);
    for (let r = 1; r <= n; r++) {
        for (const [low, idx] of byRight[r]) {
            if (low > top) {
                second = top;
                top = low;
                owner = idx;
            } else if (low > second) {
                second = low;
            }
        }
        base += r - top;
        if (owner >= 0) gain[owner] += top - second;
    }
    return base + gain.reduce((best, g) => Math.max(best, g), 0);
}
