function spiralMatrix(m, n, head) {
    const values = [];
    for (let node = head; node; node = node.next) {
        values.push(node.val);
    }
    const grid = Array.from({ length: m }, () => new Array(n).fill(-1));
    // Each cell is a [row, col] pair. Take the top row, then turn what is left a quarter turn
    // anticlockwise so its right side becomes the new top, and repeat.
    let rest = Array.from({ length: m }, (_, r) => Array.from({ length: n }, (_, c) => [r, c]));
    const order = [];
    while (rest.length > 0) {
        const topRow = rest[0];
        for (const cell of topRow) order.push(cell);
        const turned = [];
        if (rest.length > 1) {
            for (let c = topRow.length - 1; c >= 0; c--) {
                const row = [];
                for (let r = 1; r < rest.length; r++) row.push(rest[r][c]);
                turned.push(row);
            }
        }
        rest = turned;
    }
    for (let k = 0; k < values.length && k < order.length; k++) {
        const [r, c] = order[k];
        grid[r][c] = values[k];
    }
    return grid;
}
