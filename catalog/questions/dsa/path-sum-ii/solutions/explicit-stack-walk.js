function pathSum(root, targetSum) {
    const answers = [];
    const path = [];
    let total = 0;
    // Each entry is [node, true] on the way in and [node, false] on the way out.
    const pending = root ? [[root, true]] : [];
    while (pending.length > 0) {
        const [node, entering] = pending.pop();
        if (!entering) {
            total -= node.val;
            path.pop();
            continue;
        }
        total += node.val;
        path.push(node.val);
        if (!node.left && !node.right && total === targetSum) {
            answers.push([...path]);
        }
        pending.push([node, false]);
        if (node.right) pending.push([node.right, true]);
        if (node.left) pending.push([node.left, true]);
    }
    return answers;
}
