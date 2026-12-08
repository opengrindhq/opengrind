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
        if (width + w > 100) {
            lines++;
            width = w;
        } else {
            width += w;
        }
    }
    return [lines, width];
}
