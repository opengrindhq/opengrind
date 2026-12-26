/**
 * @param {string} text
 * @param {number} d
 * @return {string[]}
 */
function rotateString(text, d) {
    const n = text.length;
    // A full turn of n moves changes nothing, so only the moves left over count.
    const k = d % n;
    // The last k letters start at n - k, so the right rotation cuts there.
    return [text.slice(k) + text.slice(0, k), text.slice(n - k) + text.slice(0, n - k)];
}
