function buildTree(inorder, postorder) {
    const n = postorder.length;
    if (n === 0) return null;
    const root = new TreeNode(postorder[n - 1]);
    const stack = [root];
    let i = n - 1;
    for (let k = n - 2; k >= 0; k--) {
        const node = new TreeNode(postorder[k]);
        let parent = null;
        while (stack.length > 0 && stack[stack.length - 1].val === inorder[i]) {
            parent = stack.pop();
            i--;
        }
        if (parent !== null) {
            parent.left = node;
        } else {
            stack[stack.length - 1].right = node;
        }
        stack.push(node);
    }
    return root;
}
