function verticalTraversal(root) {
    if (!root) {
        return [];
    }
    const records = [];
    const stack = [[root, 0, 0]];
    while (stack.length > 0) {
        const [node, col, row] = stack.pop();
        records.push([col, row, node.val]);
        if (node.left) {
            stack.push([node.left, col - 1, row + 1]);
        }
        if (node.right) {
            stack.push([node.right, col + 1, row + 1]);
        }
    }
    records.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2]);
    const result = [];
    let current = null;
    for (const [col, , val] of records) {
        if (col !== current) {
            result.push([]);
            current = col;
        }
        result[result.length - 1].push(val);
    }
    return result;
}
