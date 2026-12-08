def fold_and_merge(head: ListNode) -> ListNode:
    count = 0
    node = head
    while node:
        count += 1
        node = node.next
    half = count // 2
    prev = None
    cur = head
    for _ in range(half):
        nxt = cur.next
        cur.next = prev
        prev = cur
        cur = nxt
    first, second = prev, cur
    dummy = ListNode(0, None)
    tail = dummy
    while first and second:
        tail.next = ListNode(first.val * second.val, None)
        tail = tail.next
        first = first.next
        second = second.next
    return dummy.next
