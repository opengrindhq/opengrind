function getIntersectionNode(headA, headB) {
    const seen = new Set();
    let node = headA;
    while (node !== null) {
        seen.add(node);
        node = node.next;
    }
    node = headB;
    while (node !== null) {
        if (seen.has(node)) return node;
        node = node.next;
    }
    return null;
}
