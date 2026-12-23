/**
 * @param {string} traversal
 * @return {TreeNode}
 */
function recoverFromPreorder(traversal) {
    // Read every node first as [depth, value], in the order they were written.
    const entries = [];
    let i = 0;
    while (i < traversal.length) {
        let depth = 0;
        while (traversal[i] === '-') {
            depth++;
            i++;
        }
        let value = 0;
        while (i < traversal.length && traversal[i] >= '0' && traversal[i] <= '9') {
            value = value * 10 + (traversal.charCodeAt(i) - 48);
            i++;
        }
        entries.push([depth, value]);
    }

    const nodes = entries.map((entry) => new TreeNode(entry[1]));
    // Node 0 is the root. Every later node hangs from an earlier one.
    for (let k = 1; k < entries.length; k++) {
        const depth = entries[k][0];
        // The parent is the nearest earlier node exactly one level up.
        let j = k - 1;
        while (entries[j][0] !== depth - 1) {
            j--;
        }
        const node = nodes[k];
        const parent = nodes[j];
        if (parent.left == null) {
            parent.left = node;
        } else {
            parent.right = node;
        }
    }
    return nodes[0];
}
