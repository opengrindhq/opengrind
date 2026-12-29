def insert_at_k(head, value, k):
    # Wrong on purpose: overwrites prev's link before the new node has copied it, so the rest of the list is lost.
    dummy = ListNode(0)
    dummy.next = head
    prev = dummy
    for step in range(1, k + 1):
        prev = prev.next
    node = ListNode(value)
    prev.next = node
    node.next = prev.next
    return dummy.next
