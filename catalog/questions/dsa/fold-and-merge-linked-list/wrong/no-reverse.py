def fold_and_merge(head: ListNode) -> ListNode:
    # Wrong on purpose: pairs the halves in their original order, without turning the first half around.
    count = 0
    node = head
    while node:
        count += 1
        node = node.next
    first, second = head, head
    for _ in range(count // 2):
        second = second.next
    dummy = ListNode(0, None)
    tail = dummy
    while second:
        tail.next = ListNode(first.val * second.val, None)
        tail = tail.next
        first = first.next
        second = second.next
    return dummy.next
