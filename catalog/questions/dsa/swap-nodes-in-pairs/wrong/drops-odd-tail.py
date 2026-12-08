def swap_pairs(head: ListNode) -> ListNode:
    # Wrong on purpose: a node left without a partner is never attached to the answer.
    dummy = ListNode(0)
    tail = dummy
    cur = head
    while cur and cur.next:
        a, b = cur, cur.next
        cur = b.next
        tail.next = b
        b.next = a
        a.next = None
        tail = a
    return dummy.next
