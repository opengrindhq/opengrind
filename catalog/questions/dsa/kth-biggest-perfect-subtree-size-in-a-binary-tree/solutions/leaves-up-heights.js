/**
 * @param {TreeNode} root
 * @param {number} k
 * @return {number}
 */
function kthLargestPerfectSubtree(root, k) {
    // Breadth-first order puts every parent before its children, so reading it backwards handles children first.
    const order = [root];
    for (let i = 0; i < order.length; i++) {
        if (order[i].left) order.push(order[i].left);
        if (order[i].right) order.push(order[i].right);
    }
    const height = new Map();  // height of the subtree if it is perfect, else -1
    const sizes = [];
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        let h = -1;
        if (!node.left && !node.right) {
            h = 0;
        } else if (node.left && node.right && height.get(node.left) >= 0 &&
                   height.get(node.left) === height.get(node.right)) {
            h = height.get(node.left) + 1;
        }
        height.set(node, h);
        if (h >= 0) sizes.push(2 ** (h + 1) - 1);
    }
    sizes.sort((a, b) => b - a);
    return k <= sizes.length ? sizes[k - 1] : -1;
}
