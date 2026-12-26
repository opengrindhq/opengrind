/**
 * @param {number[]} widths
 * @param {string} s
 * @return {number[]}
 */
function numberOfLines(widths, s) {
    let lines = 1;
    let width = 0;
    for (const ch of s) {
        const w = widths[ch.charCodeAt(0) - 97];
        const needed = width + w;
        if (needed > 100) {
            lines++;
            width = w;
        } else {
            width = needed;
        }
    }
    return [lines, width];
}
