def delete_max_node(head: ListNode) -> ListNode:
    # Wrong on purpose: ties replace the best node, so the last maximum is deleted.
    best = head
    best_prev = None
    prev = None
    cur = head
    while cur is not None:
        if cur.val >= best.val:
            best = cur
            best_prev = prev
        prev = cur
        cur = cur.next
    if best_prev is None:
        return head.next
    best_prev.next = best.next
    return head
