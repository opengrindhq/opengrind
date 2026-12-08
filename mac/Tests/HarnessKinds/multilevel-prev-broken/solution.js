function flatten(head) {
    const walk = (node) => {
        let last = null;
        while (node) {
            const nxt = node.next;
            if (node.child) {
                const childLast = walk(node.child);
                node.next = node.child;
                node.child = null;
                childLast.next = nxt;
                last = childLast;
            } else {
                last = node;
            }
            node = nxt;
        }
        return last;
    };
    walk(head);
    return head;
}
