def remove_elements(head, val):
    # Wrong on purpose: the head is never checked, so a head holding val stays in the list.
    cur = head
    while cur is not None and cur.next is not None:
        if cur.next.val == val:
            cur.next = cur.next.next
        else:
            cur = cur.next
    return head
