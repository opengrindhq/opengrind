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
    for (const t of totals) {
        let bigger = 0, at_least = 0;
        for (const u of totals) {
            if (u > t) bigger++;
            if (u >= t) at_least++;
        }
        // The totals equal to t fill the places after bigger, up to at_least.
        if (bigger < k && k <= at_least) return t;
    }
    return -1;
}
