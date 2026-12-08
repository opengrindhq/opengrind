/**
 * @param {number[][]} descriptions
 * @return {TreeNode}
 */
function createBinaryTree(descriptions) {
    const nodes = new Map();
    const hasParent = new Set();
    const nodeFor = (value) => {
        if (!nodes.has(value)) {
            nodes.set(value, new TreeNode(value));
        }
        return nodes.get(value);
    };
    for (const [parent, child, isLeft] of descriptions) {
        const p = nodeFor(parent);
        const c = nodeFor(child);
        if (isLeft === 1) {
            p.left = c;
        } else {
            p.right = c;
        }
        hasParent.add(child);
    }
    // The root is the one value that never appears as a child.
    for (const [value, node] of nodes) {
        if (!hasParent.has(value)) {
            return node;
        }
    }
    return null;
}
