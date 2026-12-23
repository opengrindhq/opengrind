function verticalTraversal(root) {
    if (!root) {
        return [];
    }
    const nodes = [];
    const stack = [[root, 0, 0]];
    let leftmost = 0;
    let rightmost = 0;
    while (stack.length > 0) {
        const [node, col, row] = stack.pop();
        nodes.push([col, row, node.val]);
        leftmost = Math.min(leftmost, col);
        rightmost = Math.max(rightmost, col);
        if (node.left) {
            stack.push([node.left, col - 1, row + 1]);
        }
        if (node.right) {
            stack.push([node.right, col + 1, row + 1]);
        }
    }
    const result = [];
    for (let column = leftmost; column <= rightmost; column++) {
        const found = [];
        for (const [c, row, val] of nodes) {
            if (c === column) {
                found.push([row, val]);
            }
        }
        found.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
        result.push(found.map(([, val]) => val));
    }
    return result;
}
