function construct(grid) {
    function build(r, c, size) {
        if (size === 1) return new Node(grid[r][c] === 1, true, null, null, null, null);
        const h = size / 2;
        const tl = build(r, c, h);
        const tr = build(r, c + h, h);
        const bl = build(r + h, c, h);
        const br = build(r + h, c + h, h);
        const quarters = [tl, tr, bl, br];
        if (quarters.every((q) => q.isLeaf) && quarters.every((q) => q.val === tl.val)) {
            return new Node(tl.val, true, null, null, null, null);
        }
        return new Node(false, false, tl, tr, bl, br);
    }
    return build(0, 0, grid.length);
}
