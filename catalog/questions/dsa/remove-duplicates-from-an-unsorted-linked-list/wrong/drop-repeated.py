def remove_duplicates(head):
    # Wrong on purpose: drops every node whose value repeats anywhere, including the first copy.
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
