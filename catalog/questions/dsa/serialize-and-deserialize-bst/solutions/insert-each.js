class Codec {
    serialize(root) {
        const stack = root === null ? [] : [root];
        const out = [];
        while (stack.length > 0) {
            const node = stack.pop();
            if (node.right !== null) stack.push(node.right);
            if (node.left !== null) stack.push(node.left);
            out.push(String(node.val));
        }
        return out.join(' ');
    }

    deserialize(data) {
        // Insert each value by walking down from the root. Correct, but a long path costs a walk each time.
        const values = data === '' ? [] : data.split(' ').map(Number);
        let root = null;
        for (const v of values) {
            if (root === null) {
                root = new TreeNode(v);
                continue;
            }
            let cur = root;
            while (true) {
                if (v < cur.val) {
                    if (cur.left === null) {
                        cur.left = new TreeNode(v);
                        break;
                    }
                    cur = cur.left;
                } else {
                    if (cur.right === null) {
                        cur.right = new TreeNode(v);
                        break;
                    }
                    cur = cur.right;
                }
            }
        }
        return root;
    }
}
