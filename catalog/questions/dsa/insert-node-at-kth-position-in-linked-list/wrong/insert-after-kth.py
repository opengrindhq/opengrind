def insert_at_k(head, value, k):
    # Wrong on purpose: treats k as 1-based, so the new node lands one node too far.
    if k == 0:
        return ListNode(value, head)
    cur = head
    for _ in range(k):
        cur = cur.next
    cur.next = ListNode(value, cur.next)
    return head
