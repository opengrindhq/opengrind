def delete_middle(head: ListNode) -> ListNode:
    # Wrong on purpose: takes the position before the middle when the count is even.
    size = 0
    node = head
    while node:
        size += 1
        node = node.next
    target = (size - 1) // 2
    if target == 0:
        return head.next
    prev = head
    for _ in range(target - 1):
        prev = prev.next
    prev.next = prev.next.next
    return head
