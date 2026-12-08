def remove_nth_from_end(head, n):
    dummy = ListNode(0)
    dummy.next = head
    length = 0
    cur = head
    while cur is not None:
        length += 1
        cur = cur.next
    cur = dummy
    for _ in range(length - n):
        cur = cur.next
    cur.next = cur.next.next
    return dummy.next
