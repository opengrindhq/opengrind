function insertAtK(head, value, k) {
    const dummy = new ListNode(0);
    dummy.next = head;
    let prev = dummy;
    for (let i = 0; i < k; i++) prev = prev.next;
    const node = new ListNode(value);
    node.next = prev.next;
    prev.next = node;
    return dummy.next;
}
