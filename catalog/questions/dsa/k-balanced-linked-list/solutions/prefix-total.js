function isKBalanced(head, k) {
    let total = 0;
    for (let node = head; node; node = node.next) total += node.val;
    let prefix = 0;
    for (let node = head; node; node = node.next) {
        const diff = 2 * prefix + node.val - total;
        if (Math.abs(diff) > k) return false;
        prefix += node.val;
    }
    return true;
}
