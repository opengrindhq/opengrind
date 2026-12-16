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
    # Wrong on purpose: when one list runs out, what is left of the other is dropped.
    tail.next = None
    return dummy.next


def merge_k_lists(lists):
    result = lists[0] if lists else None
    for head in lists[1:]:
        result = merge_two(result, head)
    return result
