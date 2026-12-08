class Codec {
    serialize(root) {
        const out = [];
        const go = (n) => {
            if (n === null) {
                out.push('#');
            } else {
                out.push(String(n.val));
                go(n.left);
                go(n.right);
            }
        };
        go(root);
        return out.join(',');
    }

    deserialize(data) {
        const items = data.split(',');
        let i = 0;
        const go = () => {
            const v = items[i++];
            if (v === '#') return null;
            const n = new TreeNode(Number(v));
            n.left = go();
            n.right = go();
            return n;
        };
        return go();
    }
}
