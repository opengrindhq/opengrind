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
        // The value position i needs sits at position arrows[i].
        const arrows = values.map((_, i) => i).sort((a, b) => values[a] - values[b]);
        const seen = new Array(values.length).fill(false);
        for (let start = 0; start < values.length; start++) {
            let length = 0;
            let i = start;
            while (!seen[i]) {
                seen[i] = true;
                i = arrows[i];
                length++;
            }
            const swaps = Math.max(length - 1, 0); // a loop already counted has length 0 here
            total += swaps;
        }
    }
    return total;
}
