/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function maxDifference(s, k) {
    let best = -1000000000;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        const counts = [0, 0, 0, 0, 0];
        for (let end = start; end < n; end++) {
            counts[s.charCodeAt(end) - 48]++;
            if (end - start + 1 < k) continue;
            // Every odd-count digit against every even-count digit (a zero count is even).
            for (let a = 0; a < 5; a++) {
                if (counts[a] % 2 === 1) {
                    for (let b = 0; b < 5; b++) {
                        if (counts[b] % 2 === 0) {
                            best = Math.max(best, counts[a] - counts[b]);
                        }
                    }
                }
            }
        }
    }
    return best;
}
