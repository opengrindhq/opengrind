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
                if (l + r <= distance) {
                    goodPairs++;
                }
            }
        }

        const nextDists = [];
        for (const d of leftDists) {
            if (d + 1 < distance) {
                nextDists.push(d + 1);
            }
        }
        for (const d of rightDists) {
            if (d + 1 < distance) {
                nextDists.push(d + 1);
            }
        }
        return nextDists;
    }

    dfs(root);
    return goodPairs;
}
