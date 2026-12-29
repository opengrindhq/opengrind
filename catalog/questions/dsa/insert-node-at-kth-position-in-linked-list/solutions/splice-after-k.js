function insertAtK(head, value, k) {
    const dummy = new ListNode(0);
    dummy.next = head;
    let prev = dummy;
    for (let step = 1; step <= k; step++) prev = prev.next;
    const node = new ListNode(value);
    node.next = prev.next;
    prev.next = node;
    return dummy.next;
}
