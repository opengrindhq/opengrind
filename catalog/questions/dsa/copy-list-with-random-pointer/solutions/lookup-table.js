function copyRandomList(head) {
    const copies = new Map(); // each original node -> its copy
    for (let node = head; node; node = node.next) {
        const copy = new Node(node.val);
        copies.set(node, copy);
    }
    copies.set(null, null); // an empty link is copied as an empty link
    for (let node = head; node; node = node.next) {
        const copy = copies.get(node);
        copy.next = copies.get(node.next);
        copy.random = copies.get(node.random);
    }
    return copies.get(head);
}
