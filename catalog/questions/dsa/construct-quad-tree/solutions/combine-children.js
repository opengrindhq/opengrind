function construct(grid) {
    function build(r, c, size) {
        if (size === 1) return new Node(grid[r][c] === 1, true, null, null, null, null);
        const h = size / 2;
        const tl = build(r, c, h);
        const tr = build(r, c + h, h);
        const bl = build(r + h, c, h);
        const br = build(r + h, c + h, h);
        const leaves = tl.isLeaf && tr.isLeaf && bl.isLeaf && br.isLeaf;
        const uniform = leaves && tl.val === tr.val && tr.val === bl.val && bl.val === br.val;
        let node;
        if (uniform) {
            node = new Node(tl.val, true, null, null, null, null);
        } else {
            node = new Node(false, false, tl, tr, bl, br);
        }
        return node;
    }
    return build(0, 0, grid.length);
}
