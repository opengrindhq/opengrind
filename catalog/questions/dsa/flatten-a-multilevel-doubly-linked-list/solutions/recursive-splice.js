function flatten(head) {
    const walk = (node) => {
        let last = null;
        while (node) {
            const nxt = node.next;
            if (node.child) {
                const childLast = walk(node.child);
                node.next = node.child;
                node.child.prev = node;
                node.child = null;
                childLast.next = nxt;
                if (nxt) nxt.prev = childLast;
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
