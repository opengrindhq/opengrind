function deleteMaxNode(head) {
    let largest = head.val;
    let node = head;
    while (node !== null) {
        largest = Math.max(largest, node.val);
        node = node.next;
    }
    if (head.val === largest) {
        return head.next;
    }
    let prev = head;
    while (prev.next.val !== largest) {
        prev = prev.next;
    }
    prev.next = prev.next.next;
    return head;
}
