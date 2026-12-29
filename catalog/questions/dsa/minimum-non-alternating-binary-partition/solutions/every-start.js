/**
 * @param {string} s
 * @param {number} frame
 * @return {number}
 */
function minPieces(s, frame) {
    const n = s.length;
    const INF = 1000000000;
    const best = new Array(n + 1).fill(INF); // best[i]: the fewest pieces that cover the first i characters
    best[0] = 0;
    for (let i = 1; i <= n; i++) {
        const last = i - 1; // the piece's last character
        const earliest = Math.max(0, i - frame); // any earlier start makes the piece too long
        let latest = -1; // the latest start that puts an equal pair in the piece
        for (let start = last; start >= earliest; start--) {
            if (latest < 0 && start < last && s[start] === s[start + 1]) latest = start;
            if (latest >= 0 && best[start] + 1 < best[i]) best[i] = best[start] + 1;
        }
    }
    return best[n] === INF ? -1 : best[n];
}
