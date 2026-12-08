function buildAvl(values) {
    const height = new Map();

    function h(node) {
        return node ? height.get(node) : 0;
    }

    function update(node) {
        height.set(node, 1 + Math.max(h(node.left), h(node.right)));
    }

    function rotateRight(y) {
        const x = y.left;
        y.left = x.right;
        x.right = y;
        update(y);
        update(x);
        return x;
    }

    function rotateLeft(x) {
        const y = x.right;
        x.right = y.left;
        y.left = x;
        update(x);
        update(y);
        return y;
    }

    function insert(node, value) {
        if (!node) {
            const leaf = new TreeNode(value, null, null);
            height.set(leaf, 1);
            return leaf;
        }
        if (value < node.val) node.left = insert(node.left, value);
        else node.right = insert(node.right, value);
        update(node);
        const balance = h(node.left) - h(node.right);
        if (balance > 1) {
            if (value < node.left.val) return rotateRight(node);
            node.left = rotateLeft(node.left);
            return rotateRight(node);
        }
        if (balance < -1) {
            if (value >= node.right.val) return rotateLeft(node);
            node.right = rotateRight(node.right);
            return rotateLeft(node);
        }
        return node;
    }

    let root = null;
    for (const value of values) root = insert(root, value);
    return root;
}
