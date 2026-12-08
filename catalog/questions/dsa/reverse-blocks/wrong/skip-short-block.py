def reverse_blocks(head: ListNode, blocks: list[int]) -> ListNode:
    # Wrong on purpose: a block that does not fully fit stops the work and is left alone.
    dummy = ListNode(0, head)
    prev = dummy
    for size in blocks:
        first = prev.next
        if first is None:
            break
        end = first
        count = 0
        while end is not None and count < size:
            end = end.next
            count += 1
        if count < size:
            break
        cur = first
        rev_prev = end
        for _ in range(count):
            nxt = cur.next
            cur.next = rev_prev
            rev_prev = cur
            cur = nxt
        prev.next = rev_prev
        prev = first
    return dummy.next
