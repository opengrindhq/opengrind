def remove_elements(head, val):
    # Wrong on purpose: the pointer moves forward even after a removal, so a run of matches is only partly removed.
    dummy = ListNode(0)
    dummy.next = head
    cur = dummy
    while cur.next is not None:
        if cur.next.val == val:
            cur.next = cur.next.next
        cur = cur.next
    return dummy.next
