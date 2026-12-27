class CBTInserter {
    constructor(root) {
        this.root = root;
    }

    insert(val) {
        const queue = [this.root];
        // Reading by position keeps each step O(1); shift() would move the whole array.
        for (let front = 0; front < queue.length; front++) {
            const node = queue[front];
            if (!node.left) {
                node.left = new TreeNode(val, null, null);
                return node.val;
            }
            if (!node.right) {
                node.right = new TreeNode(val, null, null);
                return node.val;
            }
            queue.push(node.left);
            queue.push(node.right);
        }
    }

    getRoot() {
        return this.root;
    }
}
