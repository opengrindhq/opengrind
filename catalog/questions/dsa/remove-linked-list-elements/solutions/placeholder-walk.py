def remove_elements(head, val):
    dummy = ListNode(0)
    dummy.next = head
    cur = dummy
    while cur.next is not None:
        if cur.next.val == val:
            cur.next = cur.next.next
        else:
            cur = cur.next
    return dummy.next
