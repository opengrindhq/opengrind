def merge_two(a, b):
    dummy = ListNode(0)
    tail = dummy
    while a is not None and b is not None:
        if a.val <= b.val:
            tail.next = a
            a = a.next
        else:
            tail.next = b
            b = b.next
        tail = tail.next
    tail.next = a if a is not None else b
    return dummy.next


def merge_k_lists(lists):
    # Wrong on purpose: only the first two lists are merged; the rest are ignored.
    first = lists[0] if lists else None
    second = lists[1] if len(lists) > 1 else None
    return merge_two(first, second)
