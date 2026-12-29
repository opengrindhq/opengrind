function countNodes(head) {
    const values = [];
    for (let node = head; node; node = node.next) {
        values.push(node.val);
    }
    return values.length;
}
