def remove_duplicates(head):
    # Wrong on purpose: only compares each node with the node right after it, as if the list were sorted.
    cur = head
    while cur and cur.next:
        if cur.next.val == cur.val:
            cur.next = cur.next.next
        else:
            cur = cur.next
    return head
