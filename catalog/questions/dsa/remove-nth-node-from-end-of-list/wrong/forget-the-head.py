def remove_nth_from_end(head, n):
    # Wrong on purpose: when the node to remove is the head, the list is handed back unchanged.
    fast = head
    slow = head
    for _ in range(n):
        fast = fast.next
    if fast is None:
        return head
    while fast.next is not None:
        fast = fast.next
        slow = slow.next
    slow.next = slow.next.next
    return head
