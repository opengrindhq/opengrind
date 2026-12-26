function maxPathSumBetweenLeaves(root) {
    // paths: for each leaf, its root path, the nodes from the root down to it.
    const paths = [];
    const trail = [];

    function walk(node) {
        trail.push(node);
        if (!node.left && !node.right) {
            paths.push([...trail]);
        } else {
            if (node.left) {
                walk(node.left);
            }
            if (node.right) {
                walk(node.right);
            }
        }
        trail.pop();
    }

    walk(root);
    let best = -1;
    for (let i = 0; i < paths.length; i++) {
        for (let j = i + 1; j < paths.length; j++) {
            const a = paths[i];
            const b = paths[j];
            let k = 0;
            while (k < Math.min(a.length, b.length) && a[k] === b[k]) {
                k++;
            }
            // top: the lowest node both root paths share. It is the highest node on the path between the leaves.
            const top = a[k - 1];
            let total = top.val;
            for (let m = k; m < a.length; m++) {
                total += a[m].val;
            }
            for (let m = k; m < b.length; m++) {
                total += b[m].val;
            }
            best = Math.max(best, total);
        }
    }
    return best;
}
