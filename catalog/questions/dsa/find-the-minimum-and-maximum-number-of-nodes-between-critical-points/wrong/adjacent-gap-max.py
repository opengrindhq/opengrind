def nodes_between_critical_points(head: ListNode) -> list[int]:
    # Wrong on purpose: the largest distance is only the widest gap between neighbouring turning points.
    min_gap = None
    widest = None
    last = None
    prev, cur = head, head.next
    index = 1
    while cur.next:
        nxt = cur.next
        if (cur.val > prev.val and cur.val > nxt.val) or (cur.val < prev.val and cur.val < nxt.val):
            if last is not None:
                gap = index - last
                if min_gap is None or gap < min_gap:
                    min_gap = gap
                if widest is None or gap > widest:
                    widest = gap
            last = index
        prev, cur = cur, nxt
        index += 1
    if min_gap is None:
        return [-1, -1]
    return [min_gap, widest]
