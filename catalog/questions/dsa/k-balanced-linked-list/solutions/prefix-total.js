function isKBalanced(head, k) {
    let total = 0;
    for (let node = head; node; node = node.next) total += node.val;
    let before = 0;
    for (let node = head; node; node = node.next) {
        // before, this node's value and after always add up to total.
        const after = total - before - node.val;
        const gap = Math.abs(before - after);
        if (gap > k) return false;
        before += node.val;
    }
    return true;
}
