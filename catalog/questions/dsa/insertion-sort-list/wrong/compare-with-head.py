def insertion_sort_list(head):
    # Wrong on purpose: only the first node of the ordered part is ever compared.
    dummy = ListNode(0, None)
    cur = head
    while cur is not None:
        nxt = cur.next
        first = dummy.next
        if first is None or cur.val < first.val:
            cur.next = dummy.next
            dummy.next = cur
        else:
            cur.next = first.next
            first.next = cur
        cur = nxt
    return dummy.next
