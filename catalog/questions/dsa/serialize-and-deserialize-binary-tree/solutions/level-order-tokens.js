class Codec {
    serialize(root) {
        let i = 0;
        const queue = [root];  // the queue holds nodes and gaps; out gets one token for each
        const out = [];
        while (i < queue.length) {
            const node = queue[i];
            i++;
            if (node === null) {
                out.push('#');
            } else {
                queue.push(node.left);
                queue.push(node.right);
                out.push(String(node.val));
            }
        }
        return out.join(',');
    }

    deserialize(data) {
        const tokens = data.split(',');
        if (tokens[0] === '#') return null;
        const root = new TreeNode(Number(tokens[0]));
        const queue = [root];
        let pos = 1;
        let i = 0;
        while (i < queue.length) {
            const node = queue[i];
            i++;
            const left = tokens[pos];
            pos++;
            if (left !== '#') {
                node.left = new TreeNode(Number(left));
                queue.push(node.left);
            }
            const right = tokens[pos];
            pos++;
            if (right !== '#') {
                node.right = new TreeNode(Number(right));
                queue.push(node.right);
            }
        }
        return root;
    }
}
