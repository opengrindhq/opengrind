class CBTInserter {
    constructor(root) {
        this.root = root;
        this.nodes = [root];
        for (let i = 0; i < this.nodes.length; i++) {
            const node = this.nodes[i];
            if (node.left) this.nodes.push(node.left);
            if (node.right) this.nodes.push(node.right);
        }
    }

    insert(val) {
        const child = new TreeNode(val, null, null);
        const parent = this.nodes[Math.floor((this.nodes.length - 1) / 2)];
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
