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
    tail.next = a if a is not None else b  # one list is used up: the other is already in order
    return dummy.next


def merge_k_lists(lists):
    result = None
    for head in lists:
        result = merge_two(result, head)
    return result
