/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function getLengthOfOptimalCompression(s, k) {
    const n = s.length;
    const INF = 1000000;
    // best[i][left]: shortest encoding of s[i:] when at most `left` more letters may be deleted.
    const best = Array.from({length: n + 1}, () => new Array(k + 1).fill(0));
    // A single letter is written alone; a longer run adds its count in decimal.
    const encodedLength = (count) => (count === 1 ? 1 : 1 + String(count).length);
    for (let i = n - 1; i >= 0; i--) {
        for (let left = 0; left <= k; left++) {
            const drop = left > 0 ? best[i + 1][left - 1] : INF;
            let keep = INF;
            if (n - i <= left) {
                best[i][left] = 0;
                continue;
            }
            let same = 0, diff = 0;
            for (let j = i; j < n; j++) {
                if (s[j] === s[i]) {
                    same++;
                } else {
                    diff++;
                    if (diff > left) break;
                }
                const runCost = encodedLength(same);
                const rest = best[j + 1][left - diff];
                keep = Math.min(keep, runCost + rest);
            }
            best[i][left] = Math.min(drop, keep);
        }
    }
    return best[0][k];
}
