/**
 * @param {number} n
 * @return {string[]}
 */
function diamond(n) {
    const width = 2 * n - 1;
    const middle = n - 1;
    const canvas = Array.from({ length: width }, () => new Array(width).fill(' '));
    for (let r = 0; r < width; r++) {
        const row_away = Math.abs(r - middle);
        for (let c = 0; c < width; c++) {
            const col_away = Math.abs(c - middle);
            const away = row_away + col_away;
            if (away <= middle) {
                const p = c - row_away;
                const digit = p % 9 + 1;
                canvas[r][c] = String(digit);
            }
        }
    }
    const lines = [];
    for (const cells of canvas) lines.push(cells.join('').trimEnd());
    return lines;
}
