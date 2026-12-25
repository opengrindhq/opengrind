/**
 * @param {number[][]} descriptions
 * @return {TreeNode}
 */
function createBinaryTree(descriptions) {
    const nodes = []; // every node built so far, in the order they were made
    const children = [];
    const find = (value) => {
        for (let i = 0; i < nodes.length; i++) {
            if (nodes[i].val === value) {
                return nodes[i];
            }
        }
        const node = new TreeNode(value);
        nodes.push(node);
        return node;
    };
    for (const [parent, child, isLeft] of descriptions) {
        const p = find(parent);
        const c = find(child);
        if (isLeft === 1) {
            p.left = c;
        } else {
            p.right = c;
        }
        children.push(child);
    }
    // The root is the one value that never appears as a child.
    for (const node of nodes) {
        if (!children.includes(node.val)) {
            return node;
        }
    }
    return null;
}
