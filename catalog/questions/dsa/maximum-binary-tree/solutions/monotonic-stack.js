function constructMaximumBinaryTree(nums) {
    const stack = [];
    for (const v of nums) {
        const node = new TreeNode(v, null, null);
        let last = null;
        while (stack.length > 0 && stack[stack.length - 1].val < v) {
            last = stack.pop();
        }
        node.left = last;
        if (stack.length > 0) stack[stack.length - 1].right = node;
        stack.push(node);
    }
    return stack[0];
}
