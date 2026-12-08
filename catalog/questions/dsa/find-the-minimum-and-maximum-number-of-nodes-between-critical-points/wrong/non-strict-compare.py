def nodes_between_critical_points(head: ListNode) -> list[int]:
    # Wrong on purpose: a node that ties with a neighbour counts as a turning point.
    first = last = None
    min_gap = None
    prev, cur = head, head.next
    index = 1
    while cur.next:
        nxt = cur.next
        if (cur.val >= prev.val and cur.val >= nxt.val) or (cur.val <= prev.val and cur.val <= nxt.val):
            if first is None:
                first = index
            else:
                gap = index - last
                if min_gap is None or gap < min_gap:
                    min_gap = gap
            last = index
        prev, cur = cur, nxt
        index += 1
    if first is None or first == last:
        return [-1, -1]
    return [min_gap, last - first]
