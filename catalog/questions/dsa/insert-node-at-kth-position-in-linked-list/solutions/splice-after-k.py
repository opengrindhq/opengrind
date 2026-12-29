def insert_at_k(head, value, k):
    dummy = ListNode(0)
    dummy.next = head
    prev = dummy
    for step in range(1, k + 1):
        prev = prev.next
    node = ListNode(value)
    node.next = prev.next
    prev.next = node
    return dummy.next
