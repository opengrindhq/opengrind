class BSTIterator {
    constructor(root) {
        // Nodes still waiting to be returned; the end of the array is the next value.
        this.pending = [];
        this.pushLeft(root);
    }

    pushLeft(node) {
        while (node) {
            this.pending.push(node);
            node = node.left;
        }
    }

    next() {
        const node = this.pending.pop();
        this.pushLeft(node.right);
        return node.val;
    }

    hasNext() {
        return this.pending.length > 0;
    }
}
