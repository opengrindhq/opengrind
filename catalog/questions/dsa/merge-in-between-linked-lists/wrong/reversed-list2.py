def merge_in_between(list1, a, b, list2):
    # Wrong on purpose: reverses list2 before splicing it in.
    head = None
    node = list2
    while node:
        nxt = node.next
        node.next = head
        head = node
        node = nxt
    before = list1
    for _ in range(a - 1):
        before = before.next
    after = before
    for _ in range(b - a + 2):
        after = after.next
    last = head
    while last.next:
        last = last.next
    before.next = head
    last.next = after
    return list1
