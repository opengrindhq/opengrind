class BSTIterator {
    constructor(root) {
        // Nodes still waiting to be returned; the end of the array is the next value.
        this.stack = [];
        this.pushLeft(root);
    }

    pushLeft(node) {
        while (node) {
            this.stack.push(node);
            node = node.left;
        }
    }

    next() {
        const node = this.stack.pop();
        this.pushLeft(node.right);
        return node.val;
    }

    hasNext() {
        return this.stack.length > 0;
    }
}
