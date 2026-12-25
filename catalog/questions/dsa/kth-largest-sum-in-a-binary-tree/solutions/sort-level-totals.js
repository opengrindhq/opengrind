function kthLargestLevelSum(root, k) {
    const totals = [];
    let level = [root];
    while (level.length > 0) {
        let total = 0;
        const next = [];
        for (const node of level) {
            total += node.val;
            if (node.left !== null) next.push(node.left);
            if (node.right !== null) next.push(node.right);
        }
        totals.push(total);
        level = next;
    }
    if (totals.length < k) return -1;
    totals.sort((a, b) => b - a); // largest first
    return totals[k - 1];
}
