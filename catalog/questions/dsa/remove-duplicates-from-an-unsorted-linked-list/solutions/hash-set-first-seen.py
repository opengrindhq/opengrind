def remove_duplicates(head):
    seen = set()
    prev = None
    cur = head
    while cur:
        if cur.val in seen:
            prev.next = cur.next
        else:
            seen.add(cur.val)
            prev = cur
        cur = cur.next
    return head
