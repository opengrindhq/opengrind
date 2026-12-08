def merge_in_between(list1, a, b, list2):
    # The node before the gap, at position a - 1.
    before = list1
    for _ in range(a - 1):
        before = before.next
    # The node after the gap, at position b + 1, is kept.
    after = before
    for _ in range(b - a + 2):
        after = after.next
    last = list2
    while last.next:
        last = last.next
    before.next = list2
    last.next = after
    return list1
