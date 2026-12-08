def sort_list_by_value(head):
    # Wrong on purpose: the chain of 1s is never joined back in.
    heads = [None, None, None]
    tails = [None, None, None]
    node = head
    while node is not None:
        following = node.next
        node.next = None
        v = node.val
        if tails[v] is None:
            heads[v] = node
        else:
            tails[v].next = node
        tails[v] = node
        node = following
    out_head = out_tail = None
    for v in (0, 2):
        if heads[v] is None:
            continue
        if out_tail is None:
            out_head = heads[v]
        else:
            out_tail.next = heads[v]
        out_tail = tails[v]
    return out_head
