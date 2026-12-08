class Codec {
    serialize(root) {
        const out = [];
        const queue = [root];
        for (let i = 0; i < queue.length; i++) {
            const node = queue[i];
            if (node === null) {
                out.push('#');
                continue;
            }
            out.push(String(node.val));
            queue.push(node.left, node.right);
        }
        return out.join(',');
    }

    deserialize(data) {
        const tokens = data.split(',');
        if (tokens[0] === '#') return null;
        const root = new TreeNode(Number(tokens[0]));
        const queue = [root];
        let pos = 1;
        for (let i = 0; i < queue.length; i++) {
            const node = queue[i];
            const left = tokens[pos++];
            if (left !== '#') {
                node.left = new TreeNode(Number(left));
                queue.push(node.left);
            }
            const right = tokens[pos++];
            if (right !== '#') {
                node.right = new TreeNode(Number(right));
                queue.push(node.right);
            }
        }
        return root;
    }
}
