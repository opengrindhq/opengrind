function minimumOperations(root) {
    // rank[j] is the position holding the value that belongs at position j.
    const swapsForLevel = (values) => {
        const rank = values.map((_, i) => i).sort((a, b) => values[a] - values[b]);
        const seen = new Array(values.length).fill(false);
        let swaps = 0;
        for (let start = 0; start < values.length; start++) {
            let length = 0;
            let i = start;
            while (!seen[i]) {
                seen[i] = true;
                i = rank[i];
                length++;
            }
            if (length > 0) swaps += length - 1;
        }
        return swaps;
    };

    let total = 0;
    let level = [root];
    while (level.length > 0) {
        total += swapsForLevel(level.map((node) => node.val));
        const next = [];
        for (const node of level) {
            if (node.left !== null) next.push(node.left);
            if (node.right !== null) next.push(node.right);
        }
        level = next;
    }
    return total;
}
