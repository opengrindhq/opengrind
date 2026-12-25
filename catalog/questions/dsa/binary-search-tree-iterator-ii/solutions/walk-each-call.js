class BSTIterator {
    /**
     * @param {TreeNode} root
     */
    constructor(root) {
        this.root = root;
        this.pos = -1;
    }

    _values() {
        const out = [];
        const stack = [];
        let node = this.root;
        while (stack.length > 0 || node) {
            while (node) {
                stack.push(node);
                node = node.left;
            }
            const current = stack.pop();
            out.push(current.val);
            node = current.right;
        }
        return out;
    }

    /** @return {boolean} */
    hasNext() {
        const values = this._values();
        return this.pos + 1 < values.length;
    }

    /** @return {number} */
    next() {
        this.pos += 1;
        const values = this._values();
        return values[this.pos];
    }

    /** @return {boolean} */
    hasPrev() {
        return this.pos >= 1;
    }

    /** @return {number} */
    prev() {
        this.pos -= 1;
        const values = this._values();
        return values[this.pos];
    }
}
