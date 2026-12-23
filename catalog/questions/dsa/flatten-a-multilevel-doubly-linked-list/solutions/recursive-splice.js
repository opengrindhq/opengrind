function flatten(head) {
    // Flattens the list that starts at node, and returns the last node of the result.
    const walk = (node) => {
        let last = null;
        while (node) {
            const rest = node.next;  // save it: the splice overwrites this link
            if (node.child) {
                const first = node.child;
                const tail = walk(first);  // the child list is flat now, and ends at tail
                node.next = first;
                first.prev = node;
                node.child = null;
                tail.next = rest;
                if (rest) rest.prev = tail;
                last = tail;
            } else {
                last = node;
            }
            node = rest;
        }
        return last;
    };
    walk(head);
    return head;
}
