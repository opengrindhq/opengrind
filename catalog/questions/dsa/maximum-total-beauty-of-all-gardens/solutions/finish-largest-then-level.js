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
    const prefix = [0];
    for (const f of sorted) prefix.push(prefix[prefix.length - 1] + f);
    let best = 0, costComplete = 0;
    for (let c = 0; c <= n; c++) {
        if (c > 0) costComplete += Math.max(0, target - sorted[n - c]);
        if (costComplete > newFlowers) break;
        if (c === n) {
            const score = n * full;
            best = Math.max(best, score);
            break;
        }
        const budget = newFlowers - costComplete;
        const rest = n - c;
        let low = sorted[0], high = target - 1;
        while (low < high) {
            const mid = Math.floor((low + high + 1) / 2);
            const cnt = Math.min(rest, countBelow(sorted, mid));
            const cost = mid * cnt - prefix[cnt];
            if (cost <= budget) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        const score = c * full + low * partial;
        best = Math.max(best, score);
    }
    return best;
}

function countBelow(sorted, value) {
    let lo = 0, hi = sorted.length;
    while (lo < hi) {
        const middle = (lo + hi) >>> 1;
        if (sorted[middle] < value) {
            lo = middle + 1;
        } else {
            hi = middle;
        }
    }
    return lo;
}
