function sumEvenGrandparent(root) {
    let looks = 0; // how many nodes all the searches looked at

    function parentOf(child) {
        const stack = [root];
        while (stack.length > 0) {
            const node = stack.pop();
            looks++;
            if (node.left === child || node.right === child) return node;
            for (const below of [node.left, node.right]) {
                if (below !== null) stack.push(below);
            }
        }
        return null;
    }

    let total = 0;
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        const parent = parentOf(node);
        const grand = parent !== null ? parentOf(parent) : null;
        if (grand !== null && grand.val % 2 === 0) total += node.val;
        for (const child of [node.left, node.right]) {
            if (child !== null) stack.push(child);
        }
    }
    return total;
}
