class Codec {
    serialize(root) {
        const parts = []; // one token for each node written
        const stack = [root]; // nodes still to write
        while (stack.length > 0) {
            const node = stack.pop();
            parts.push(`${node.val}:${node.children.length}`);
            // Last child first, so the first child ends up on top.
            for (let i = node.children.length - 1; i >= 0; i--) stack.push(node.children[i]);
        }
        return parts.join(',');
    }

    deserialize(data) {
        let rebuilt = null;
        const tokens = data.split(',');
        const openNodes = []; // each entry: [node, children still to read]
        for (const token of tokens) {
            const [value, count] = token.split(':').map(Number);
            const node = new Node(value, []);
            if (openNodes.length > 0) {
                const parent = openNodes[openNodes.length - 1];
                parent[0].children.push(node);
                parent[1] -= 1;
                if (parent[1] === 0) openNodes.pop();
            } else {
                rebuilt = node;
            }
            if (count > 0) openNodes.push([node, count]);
        }
        return rebuilt;
    }
}
