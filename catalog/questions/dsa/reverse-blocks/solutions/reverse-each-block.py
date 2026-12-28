def reverse_blocks(head: ListNode, blocks: list[int]) -> ListNode:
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
        cur = first
        rev_prev = end
        for _ in range(count):
            nxt = cur.next
            cur.next = rev_prev
            rev_prev = cur
            cur = nxt
        prev.next = rev_prev
        prev = first
        last_block = count < size
        if last_block:
            break
    return dummy.next
