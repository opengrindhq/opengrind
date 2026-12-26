/**
 * @param {TreeNode} root
 * @return {TreeNode}
 */
function reverseOddLevels(root) {
    let nodes = root !== null ? [root] : [];
    let level = 0;
    while (nodes.length > 0) {
        const odd = level % 2 === 1;
        const values = nodes.map((node) => node.val);
        const newValues = odd ? [...values].reverse() : values;
        nodes.forEach((node, i) => { node.val = newValues[i]; });
        // Values move, nodes don't, so the children still come out left to right.
        const nextNodes = [];
        for (const node of nodes) {
            if (node.left !== null) {
                nextNodes.push(node.left);
                nextNodes.push(node.right);
            }
        }
        nodes = nextNodes;
        level++;
    }
    return root;
}
