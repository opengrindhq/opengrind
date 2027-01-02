/**
 * @param {string} s
 * @return {number}
 */
function maxDifferingPositions(s) {
    const counts = new Array(26).fill(0);
    for (const ch of s) {
        counts[ch.charCodeAt(0) - 97]++;
    }
    const top = Math.max(...counts);
    const n = s.length;
    const others = n - top;
    const forced = Math.max(0, top - others);
    return n - forced;
}
