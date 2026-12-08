/**
 * @param {number[]} strength
 * @param {number} k
 * @return {number}
 */
function findMinimumTime(strength, k) {
    const n = strength.length;
    // best[mask]: the least minutes that break exactly the locks in mask.
    const best = new Array(1 << n).fill(Infinity);
    best[0] = 0;
    for (let mask = 0; mask < (1 << n); mask++) {
        if (best[mask] === Infinity) continue;
        let broken = 0;
        for (let i = 0; i < n; i++) if (mask >> i & 1) broken++;
        const factor = 1 + broken * k;
        for (let i = 0; i < n; i++) {
            if (mask >> i & 1) continue;
            const minutes = Math.ceil(strength[i] / factor);
            const next = mask | 1 << i;
            best[next] = Math.min(best[next], best[mask] + minutes);
        }
    }
    return best[(1 << n) - 1];
}
