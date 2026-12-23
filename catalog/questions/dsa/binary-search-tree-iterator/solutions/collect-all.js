class BSTIterator {
    constructor(root) {
        // One in-order walk, kept as a list. In a search tree this list is already ascending.
        this.values = [];
        this.pos = 0;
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
    }

    next() {
        this.pos += 1;
        return this.values[this.pos - 1];
    }

    hasNext() {
        return this.pos < this.values.length;
    }
}
