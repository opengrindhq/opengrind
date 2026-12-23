/**
 * @param {TreeNode} root
 * @return {number}
 */
function widthOfBinaryTree(root) {
    let best = 0;
    let row = [[root, 0]];
    while (row.length > 0) {
        const first = row[0][1];
        const last = row[row.length - 1][1];
        const width = last - first + 1;
        best = Math.max(best, width);
        const nextRow = [];
        for (const [node, pos] of row) {
            const rel = 2 * (pos - first);
            if (node.left) nextRow.push([node.left, rel]);
            if (node.right) nextRow.push([node.right, rel + 1]);
        }
        row = nextRow;
    }
    return best;
}
