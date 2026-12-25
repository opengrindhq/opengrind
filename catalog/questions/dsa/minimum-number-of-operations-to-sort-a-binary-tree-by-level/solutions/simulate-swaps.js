function minimumOperations(root) {
    let total = 0;
    let level = [root];
    while (level.length > 0) {
        const values = level.map((node) => node.val);
        const target = [...values].sort((a, b) => a - b);
        for (let i = 0; i < values.length; i++) {
            if (values[i] !== target[i]) {
                const j = values.indexOf(target[i], i);
                [values[i], values[j]] = [values[j], values[i]];
                total++;
            }
        }
        const next = [];
        for (const node of level) {
            if (node.left !== null) next.push(node.left);
            if (node.right !== null) next.push(node.right);
        }
        level = next;
    }
    return total;
}
