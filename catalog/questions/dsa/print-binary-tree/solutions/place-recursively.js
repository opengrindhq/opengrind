function printTree(root) {
    const h = height(root);
    const cols = 2 ** (h + 1) - 1;
    const grid = Array.from({ length: h + 1 }, () => new Array(cols).fill(""));
    place(root, 0, 2 ** h - 1, h, grid);
    return grid;
}

function height(node) {
    if (!node) return -1;
    return 1 + Math.max(height(node.left), height(node.right));
}

function place(node, row, col, h, grid) {
    grid[row][col] = String(node.val);
    if (!node.left && !node.right) return;
    const step = 2 ** (h - row - 1);
    if (node.left) place(node.left, row + 1, col - step, h, grid);
    if (node.right) place(node.right, row + 1, col + step, h, grid);
}
