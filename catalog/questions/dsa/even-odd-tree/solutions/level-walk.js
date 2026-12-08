function isEvenOddTree(root) {
    let row = [root];
    let level = 0;
    while (row.length > 0) {
        let hasPrev = false;
        let prev = 0;
        const below = [];
        for (const node of row) {
            const v = node.val;
            if (level % 2 === 0) {
                if (v % 2 === 0 || (hasPrev && v <= prev)) return false;
            } else {
                if (v % 2 !== 0 || (hasPrev && v >= prev)) return false;
            }
            hasPrev = true;
            prev = v;
            if (node.left !== null) below.push(node.left);
            if (node.right !== null) below.push(node.right);
        }
        row = below;
        level++;
    }
    return true;
}
