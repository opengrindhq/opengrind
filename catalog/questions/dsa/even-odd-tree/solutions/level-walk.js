function isEvenOddTree(root) {
    let below = [root];
    let level = -1;
    while (below.length > 0) {
        const row = below;
        below = [];
        level++;
        const wantsOdd = level % 2 === 0;  // level 0 holds odd values, level 1 even ones, and so on
        let hasPrev = false;  // a new level starts with nothing to compare against
        let prev = 0;
        for (const node of row) {
            const value = node.val;
            if (wantsOdd) {
                if (value % 2 === 0 || (hasPrev && value <= prev)) return false;
            } else {
                if (value % 2 !== 0 || (hasPrev && value >= prev)) return false;
            }
            hasPrev = true;
            prev = value;
            if (node.left !== null) below.push(node.left);
            if (node.right !== null) below.push(node.right);
        }
    }
    return true;
}
