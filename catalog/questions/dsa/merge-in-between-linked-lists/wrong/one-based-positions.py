def merge_in_between(list1, a, b, list2):
    # Wrong on purpose: walks one node too far, as if the head were position 1, so the gap starts late.
    before = list1
    for _ in range(a):
        before = before.next
    after = before
    for _ in range(b - a + 2):
        after = after.next
    last = list2
    while last.next:
        last = last.next
    before.next = list2
    last.next = after
    return list1
