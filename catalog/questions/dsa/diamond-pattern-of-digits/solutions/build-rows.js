/**
 * @param {number} n
 * @return {string[]}
 */
function diamond(n) {
    const lines = [];
    const width = 2 * n - 1;
    for (let r = 0; r < width; r++) {
        const half = n - 1 - Math.abs(r - (n - 1));
        const length = 2 * half + 1;
        let line = ' '.repeat(n - 1 - half);
        for (let j = 0; j < length; j++) line += String(j % 9 + 1);
        lines.push(line);
    }
    return lines;
}
