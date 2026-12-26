/**
 * @param {string} s
 * @return {number}
 */
function largestVariance(s) {
    let best = 0;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        const counts = new Array(26).fill(0);
        for (let end = start; end < n; end++) {
            counts[s.charCodeAt(end) - 97]++;
            // The largest gap between two letters that occur is the most of one minus the least of another.
            let most = 0;
            let least = n;
            for (const k of counts) {
                if (k === 0) continue;
                most = Math.max(most, k);
                least = Math.min(least, k);
            }
            const gap = most - least;
            best = Math.max(best, gap);
        }
    }
    return best;
}
