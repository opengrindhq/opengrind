/**
 * @param {number[]} flowers
 * @param {number} newFlowers
 * @param {number} target
 * @param {number} full
 * @param {number} partial
 * @return {number}
 */
function maximumBeauty(flowers, newFlowers, target, full, partial) {
    const sorted = [...flowers].sort((a, b) => a - b);
    const n = sorted.length;
    if (sorted[0] >= target) return n * full;
    let best = 0;
    for (let c = 0; c <= n; c++) {
        const rest = n - c; // the smallest gardens stay incomplete
        let costComplete = 0;
        for (let i = rest; i < n; i++) costComplete += Math.max(0, target - sorted[i]);
        if (costComplete > newFlowers) break;
        if (c === n) {
            const score = n * full;
            best = Math.max(best, score);
            break;
        }
        const budget = newFlowers - costComplete;
        let level = sorted[0];
        while (level + 1 < target) {
            // Add up what lifting every garden below level + 1 costs.
            let cost = 0;
            for (let i = 0; i < rest; i++) cost += Math.max(0, level + 1 - sorted[i]);
            if (cost > budget) break;
            level++;
        }
        const score = c * full + level * partial;
        best = Math.max(best, score);
    }
    return best;
}
