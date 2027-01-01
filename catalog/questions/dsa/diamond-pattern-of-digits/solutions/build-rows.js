/**
 * @param {number} n
 * @return {string[]}
 */
function diamond(n) {
    const width = 2 * n - 1;
    const middle = n - 1;
    const lines = [];
    for (let r = 0; r < width; r++) {
        const pad = Math.abs(r - middle);
        const half = middle - pad;
        const length = half + 1 + half;
        let line = ' '.repeat(pad);
        for (let p = 0; p < length; p++) line += String(p % 9 + 1);
        lines.push(line);
    }
    return lines;
}
