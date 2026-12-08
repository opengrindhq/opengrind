function deleteNode(node) {
    const following = node.next;
    node.val = following.val;
    node.next = following.next;
}
