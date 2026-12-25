class BSTIterator {
    /**
     * @param {TreeNode} root
     */
    constructor(root) {
        this.values = [];
        const stack = [];
        let node = root;
        while (stack.length > 0 || node) {
            while (node) {
                stack.push(node);
                node = node.left;
            }
            const current = stack.pop();
            this.values.push(current.val);
            node = current.right;
        }
        this.pos = -1;
    }

    /** @return {boolean} */
    hasNext() {
        return this.pos + 1 < this.values.length;
    }

    /** @return {number} */
    next() {
        this.pos += 1;
        return this.values[this.pos];
    }

    /** @return {boolean} */
    hasPrev() {
        return this.pos >= 1;
    }

    /** @return {number} */
    prev() {
        this.pos -= 1;
        return this.values[this.pos];
    }
}
