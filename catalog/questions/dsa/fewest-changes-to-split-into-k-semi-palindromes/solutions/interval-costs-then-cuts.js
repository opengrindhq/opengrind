/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function minimumChanges(s, k) {
    const INF = 1000000000;
    const n = s.length;
    // cost[l][r] is the fewest changes that make the piece s[l..r-1] a semi-palindrome.
    const cost = [];
    for (let l = 0; l <= n; l++) cost.push(new Array(n + 1).fill(INF));
    for (let l = 0; l < n; l++) {
        for (let r = l + 2; r <= n; r++) {
            const length = r - l;
            let best = INF;
            for (let d = 1; d < length; d++) {
                if (length % d !== 0) continue;
                const m = length / d;
                let changes = 0;
                for (let g = 0; g < d; g++) {
                    for (let t = 0; t < Math.floor(m / 2); t++) {
                        if (s[l + g + t * d] !== s[l + g + (m - 1 - t) * d]) changes++;
                    }
                }
                best = Math.min(best, changes);
            }
            cost[l][r] = best;
        }
    }
    let prev = new Array(n + 1).fill(INF);
    prev[0] = 0;
    for (let piece = 0; piece < k; piece++) {
        const cur = new Array(n + 1).fill(INF);
        for (let i = 1; i <= n; i++) {
            for (let p = 0; p < i; p++) {
                if (prev[p] >= INF || cost[p][i] >= INF) continue;
                cur[i] = Math.min(cur[i], prev[p] + cost[p][i]);
            }
        }
        prev = cur;
    }
    return prev[n];
}
