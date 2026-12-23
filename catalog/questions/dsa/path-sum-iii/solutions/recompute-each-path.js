function pathSum(root, targetSum) {
    if (!root) {
        return 0;
    }
    const parent = new Map([[root, null]]);
    const order = [root];
    for (const node of order) {
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
                order.push(child);
            }
        }
    }
    let found = 0;
    for (const end of order) {
        const starts = []; // every node a path ending here can start at
        const sums = []; // the sum of the path from each of them
        for (let start = end; start; start = parent.get(start)) {
            // Add the values from end up to start again each time, instead of reusing a total.
            let total = end.val;
            for (let node = end; node !== start; ) {
                node = parent.get(node);
                total += node.val;
            }
            starts.push(start);
            sums.push(total);
            if (total === targetSum) {
                found++;
            }
        }
    }
    return found;
}
