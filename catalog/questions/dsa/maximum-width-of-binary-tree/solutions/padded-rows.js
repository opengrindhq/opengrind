/**
 * @param {TreeNode} root
 * @return {number}
 */
function widthOfBinaryTree(root) {
    let best = 0;
    let row = [root];
    while (row.some((node) => node !== null)) {
        const filled = [];
        for (let i = 0; i < row.length; i++) {
            if (row[i] !== null) filled.push(i);
        }
        const first = filled[0];
        const last = filled[filled.length - 1];
        const width = last - first + 1;
        best = Math.max(best, width);
        const nextRow = [];
        for (const node of row) {
            nextRow.push(node !== null ? node.left : null);
            nextRow.push(node !== null ? node.right : null);
        }
        row = nextRow;
    }
    return best;
}
