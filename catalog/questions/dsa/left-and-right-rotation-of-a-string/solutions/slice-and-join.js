/**
 * @param {string} text
 * @param {number} d
 * @return {string[]}
 */
function rotateString(text, d) {
    const n = text.length;
    const k = d % n;
    return [text.slice(k) + text.slice(0, k), text.slice(n - k) + text.slice(0, n - k)];
}
