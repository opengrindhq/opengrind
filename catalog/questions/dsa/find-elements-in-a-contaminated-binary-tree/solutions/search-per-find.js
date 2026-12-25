class FindElements {
    /**
     * @param {TreeNode} root
     */
    constructor(root) {
        this.root = root;
    }

    /**
     * @param {number} target
     * @return {boolean}
     */
    find(target) {
        // Walk the tree again for every call, passing each node's value down from its parent.
        const stack = [[this.root, 0]];
        while (stack.length > 0) {
            const [node, value] = stack.pop();
            if (value === target) return true;
            if (node.left) stack.push([node.left, 2 * value + 1]);
            if (node.right) stack.push([node.right, 2 * value + 2]);
        }
        return false;
    }
}
