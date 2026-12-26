def merge_in_between(list1, a, b, list2):
    # The node before the gap, at position a - 1.
    lead = a - 1
    before = list1
    for step in range(1, lead + 1):
        before = before.next
    # The first node kept after the gap, at position b + 1.
    across = b - a + 2
    after = before
    for step in range(1, across + 1):
        after = after.next
    last = list2
    while last.next:
        last = last.next
    before.next = list2
    last.next = after
    return list1
