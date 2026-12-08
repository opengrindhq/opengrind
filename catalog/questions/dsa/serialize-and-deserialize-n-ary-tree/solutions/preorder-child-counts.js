class Codec {
    serialize(root) {
        const parts = [];
        const stack = [root];
        while (stack.length > 0) {
            const node = stack.pop();
            parts.push(`${node.val}:${node.children.length}`);
            for (let i = node.children.length - 1; i >= 0; i--) stack.push(node.children[i]);
        }
        return parts.join(',');
    }

    deserialize(data) {
        let root = null;
        const open = []; // each entry: [node, children still to read]
        for (const token of data.split(',')) {
            const [value, count] = token.split(':').map(Number);
            const node = new Node(value, []);
            if (open.length === 0) {
                root = node;
            } else {
                const top = open[open.length - 1];
                top[0].children.push(node);
                top[1] -= 1;
                if (top[1] === 0) open.pop();
            }
            if (count > 0) open.push([node, count]);
        }
        return root;
    }
}
