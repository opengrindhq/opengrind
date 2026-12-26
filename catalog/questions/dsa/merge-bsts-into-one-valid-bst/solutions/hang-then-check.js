/**
 * @param {TreeNode[]} trees
 * @return {TreeNode}
 */
function canMerge(trees) {
    const n = trees.length;
    const rootOf = new Map();
    trees.forEach((t, i) => rootOf.set(t.val, i));

    const attached = new Map();
    const leaves = [];
    const targets = [];
    let total = 0;
    trees.forEach((t) => {
        const stack = [t];
        while (stack.length) {
            const node = stack.pop();
            total++;
            if (!node.left && !node.right && node !== t && rootOf.has(node.val)) {
                const match = rootOf.get(node.val);
                leaves.push(node);
                targets.push(match);
                attached.set(node.val, (attached.get(node.val) || 0) + 1);
            }
            if (node.left) stack.push(node.left);
            if (node.right) stack.push(node.right);
        }
    });
    for (const count of attached.values()) {
        if (count > 1) return null;
    }
    const finals = [];
    trees.forEach((t, i) => {
        if (!attached.has(t.val)) finals.push(i);
    });
    if (finals.length !== 1) return null;

    leaves.forEach((leaf, k) => {
        const other = trees[targets[k]];
        leaf.left = other.left;
        leaf.right = other.right;
    });

    const root = trees[finals[0]];
    let seen = 0, prev = null;
    const stack = [];
    let node = root;
    while (node || stack.length) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        if (prev !== null && node.val <= prev) return null;
        prev = node.val;
        seen++;
        node = node.right;
    }
    return seen === total - (n - 1) ? root : null;
}
