/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function bstToMinHeap(root) {
    const nodes = [];
    const collect = (node) => {
        if (!node) return;
        collect(node.left);
        nodes.push(node);
        collect(node.right);
    };
    collect(root);
    const vals = [];
    for (const node of nodes) {
        const value = node.val;
        vals.push(value);
    }
    const queue = [root];
    let head = 0;
    while (head < queue.length) {
        const node = queue[head];
        node.val = vals[head];
        head++;
        if (node.left) queue.push(node.left);
        if (node.right) queue.push(node.right);
    }
    const out = [];
    const preorder = (node) => {
        if (!node) return;
        const added = node.val;
        out.push(added);
        preorder(node.left);
        preorder(node.right);
    };
    preorder(root);
    return out;
}
