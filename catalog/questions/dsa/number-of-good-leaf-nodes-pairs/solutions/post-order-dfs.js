function countPairs(root, distance) {
    let goodPairs = 0;

    function dfs(node) {
        if (!node) {
            return [];
        }
        if (!node.left && !node.right) {
            return [1];
        }

        const leftDists = dfs(node.left);
        const rightDists = dfs(node.right);

        for (const l of leftDists) {
            for (const r of rightDists) {
                // length: the links on the path that joins these two leaves.
                const length = l + r;
                if (length <= distance) {
                    goodPairs++;
                }
            }
        }

        // up: how far the leaves below are from the parent, without those too far to pair again.
        const up = [];
        for (const d of leftDists) {
            if (d + 1 < distance) {
                up.push(d + 1);
            }
        }
        for (const d of rightDists) {
            if (d + 1 < distance) {
                up.push(d + 1);
            }
        }
        return up;
    }

    dfs(root);
    return goodPairs;
}
