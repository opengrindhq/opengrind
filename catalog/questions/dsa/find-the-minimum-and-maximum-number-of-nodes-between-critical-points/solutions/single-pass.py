def nodes_between_critical_points(head: ListNode) -> list[int]:
    first = last = None
    min_gap = max_gap = None
    prev, cur = head, head.next
    index = 1
    while cur.next:
        nxt = cur.next
        peak = cur.val > prev.val and cur.val > nxt.val
        valley = cur.val < prev.val and cur.val < nxt.val
        if peak or valley:
            if first is None:
                first = index
            else:
                gap = index - last
                if min_gap is None or gap < min_gap:
                    min_gap = gap
                max_gap = index - first
            last = index
        prev, cur = cur, nxt
        index += 1
    if first is None or first == last:
        return [-1, -1]
    return [min_gap, max_gap]
