function construct(grid) {
    function scan(r, c, size) {
        const first = grid[r][c];
        for (let i = r; i < r + size; i++) {
            for (let j = c; j < c + size; j++) {
                if (grid[i][j] !== first) return false;
            }
        }
        return true;
    }

    function build(r, c, size) {
        const uniform = scan(r, c, size);
        if (uniform) return new Node(grid[r][c] === 1, true, null, null, null, null);
        const h = size / 2;
        const tl = build(r, c, h);
        const tr = build(r, c + h, h);
        const bl = build(r + h, c, h);
        const br = build(r + h, c + h, h);
        return new Node(false, false, tl, tr, bl, br);
    }

    return build(0, 0, grid.length);
}
