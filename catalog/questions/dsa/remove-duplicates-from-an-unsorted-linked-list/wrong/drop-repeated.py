def remove_duplicates(head):
    # Wrong on purpose: removes every node whose value appears more than once, including the first one.
    counts = {}
    cur = head
    while cur:
        counts[cur.val] = counts.get(cur.val, 0) + 1
        cur = cur.next
    dummy = ListNode(0, head)
    prev = dummy
    cur = head
    while cur:
        if counts[cur.val] > 1:
            prev.next = cur.next
        else:
            prev = cur
        cur = cur.next
    return dummy.next
