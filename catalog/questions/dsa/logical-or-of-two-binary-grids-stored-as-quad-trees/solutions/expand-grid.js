/**
 * @param {Node} tree1
 * @param {Node} tree2
 * @return {Node}
 */
function logicalOr(tree1, tree2) {
    const height = (node) => {
        if (node.isLeaf) return 0;
        return 1 + Math.max(height(node.topLeft), height(node.topRight), height(node.bottomLeft), height(node.bottomRight));
    };

    const side = 2 ** Math.max(height(tree1), height(tree2));
    const grid = Array.from({ length: side }, () => Array(side).fill(false));

    const paint = (node, size, row, col) => {
        if (node.isLeaf) {
            if (node.val) {
                for (let r = row; r < row + size; r++) {
                    for (let c = col; c < col + size; c++) grid[r][c] = true;
                }
            }
            return;
        }
        const half = size / 2;
        paint(node.topLeft, half, row, col);
        paint(node.topRight, half, row, col + half);
        paint(node.bottomLeft, half, row + half, col);
        paint(node.bottomRight, half, row + half, col + half);
    };

    paint(tree1, side, 0, 0);
    paint(tree2, side, 0, 0);

    const build = (row, col, size) => {
        const value = grid[row][col];
        let uniform = true;
        for (let r = row; r < row + size && uniform; r++) {
            for (let c = col; c < col + size && uniform; c++) uniform = grid[r][c] === value;
        }
        if (uniform) return new Node(value, true);
        const half = size / 2;
        return new Node(false, false, build(row, col, half), build(row, col + half, half),
            build(row + half, col, half), build(row + half, col + half, half));
    };

    return build(0, 0, side);
}
