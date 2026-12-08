class Codec {
    serialize(root) {
        const out = [];
        const stack = root === null ? [] : [root];
        while (stack.length > 0) {
            const node = stack.pop();
            out.push(String(node.val));
            if (node.right !== null) stack.push(node.right);
            if (node.left !== null) stack.push(node.left);
        }
        return out.join(' ');
    }

    deserialize(data) {
        if (data === '') return null;
        const values = data.split(' ').map(Number);
        const root = new TreeNode(values[0]);
        const stack = [root];
        for (let i = 1; i < values.length; i++) {
            const node = new TreeNode(values[i]);
            let parent = null;
            while (stack.length > 0 && stack[stack.length - 1].val < node.val) parent = stack.pop();
            if (parent !== null) parent.right = node;
            else stack[stack.length - 1].left = node;
            stack.push(node);
        }
        return root;
    }
}
