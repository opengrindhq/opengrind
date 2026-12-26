def merge_in_between(list1, a, b, list2):
    # Wrong on purpose: walks one node too far, as if the head were position 1, so the gap starts late.
    lead = a
    before = list1
    for _ in range(lead):
        before = before.next
    across = b - a + 2
    after = before
    for _ in range(across):
        after = after.next
    last = list2
    while last.next:
        last = last.next
    before.next = list2
    last.next = after
    return list1
