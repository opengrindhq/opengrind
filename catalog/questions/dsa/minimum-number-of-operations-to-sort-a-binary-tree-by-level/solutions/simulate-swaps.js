function minimumOperations(root) {
    let total = 0;
    let below = [root];
    while (below.length > 0) {
        const level = below;
        below = [];
        for (const node of level) {
            if (node.left !== null) below.push(node.left);
            if (node.right !== null) below.push(node.right);
        }
        const values = level.map((node) => node.val);
        const target = [...values].sort((a, b) => a - b);
        for (let i = 0; i < values.length; i++) {
            if (values[i] !== target[i]) {
                const j = values.indexOf(target[i], i);
                [values[i], values[j]] = [values[j], values[i]];
                total++;
            }
        }
    }
    return total;
}
