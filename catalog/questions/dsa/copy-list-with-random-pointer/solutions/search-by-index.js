function copyRandomList(head) {
    const nodes = [];
    const copies = [];
    for (let node = head; node; node = node.next) {
        nodes.push(node);
        copies.push(new Node(node.val));
    }
    for (let i = 0; i < nodes.length; i++) {
        const node = nodes[i];
        const copy = copies[i];
        if (i + 1 < nodes.length) copy.next = copies[i + 1];
        if (node.random) {
            let j = 0;
            while (nodes[j] !== node.random) j++; // compare nodes, not values
            copy.random = copies[j];
        }
    }
    return copies.length ? copies[0] : null;
}
