def insert_at_k(head, value, k):
    dummy = ListNode(0, head)
    prev = dummy
    for _ in range(k):
        prev = prev.next
    prev.next = ListNode(value, prev.next)
    return dummy.next
