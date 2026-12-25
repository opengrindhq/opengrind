function isEvenOddTree(root) {
    let row = [root];
    let level = 0;
    while (row.length > 0) {
        const wantsOdd = level % 2 === 0;  // level 0 holds odd values, level 1 even ones, and so on
        let hasPrev = false;  // a new level starts with nothing to compare against
        let prev = 0;
        const below = [];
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
        row = below;
        level++;
    }
    return true;
}
