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
    pending = [head for head in lists if head is not None]
    if not pending:
        return None
    while len(pending) > 1:
        merged = []
        for i in range(0, len(pending), 2):
            left = pending[i]
            if i + 1 < len(pending):
                right = pending[i + 1]
                merged.append(merge_two(left, right))
            else:
                merged.append(left)  # no partner this round: carry it over
        pending = merged
    return pending[0]
