class FindElements {
    /**
     * @param {TreeNode} root
     */
    constructor(root) {
        // Every value the tree can hold, recovered once when the object is built.
        this.values = new Set();
        this.recover(root, 0);
    }

    recover(node, value) {
        if (!node) return;
        this.values.add(value);
        this.recover(node.left, 2 * value + 1);
        this.recover(node.right, 2 * value + 2);
    }

    /**
     * @param {number} target
     * @return {boolean}
     */
    find(target) {
        return this.values.has(target);
    }
}
