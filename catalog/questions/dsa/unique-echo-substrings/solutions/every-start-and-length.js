/**
 * @param {string} text
 * @return {number}
 */
function distinctEchoSubstrings(text) {
    const n = text.length;
    const seen = new Set();
    for (let half = 1; half <= Math.floor(n / 2); half++) {
        for (let start = 0; start + 2 * half <= n; start++) {
            const end = start + 2 * half;
            const piece = text.slice(start, start + half);
            const after = text.slice(start + half, end);
            if (piece === after) {
                seen.add(piece + after);
            }
        }
    }
    return seen.size;
}
