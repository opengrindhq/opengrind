class CBTInserter {
    constructor(root) {
        this.root = root;
        // Every node in level order. The loop also reaches the nodes it adds.
        this.nodes = [root];
        for (let i = 0; i < this.nodes.length; i++) {
            const node = this.nodes[i];
            if (node.left) this.nodes.push(node.left);
            if (node.right) this.nodes.push(node.right);
        }
    }

    insert(val) {
        const child = new TreeNode(val, null, null);
        const k = this.nodes.length;         // the position the new node takes
        const p = Math.floor((k - 1) / 2);   // the position of its parent
        const parent = this.nodes[p];
        if (!parent.left) {
            parent.left = child;
        } else {
            parent.right = child;
        }
        this.nodes.push(child);
        return parent.val;
    }

    getRoot() {
        return this.root;
    }
}
