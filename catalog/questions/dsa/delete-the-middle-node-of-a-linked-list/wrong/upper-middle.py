def delete_middle(head: ListNode) -> ListNode:
    # Wrong on purpose: takes the position after the middle when the count is odd.
    size = 0
    node = head
    while node:
        size += 1
        node = node.next
    target = (size + 1) // 2
    prev = head
    for _ in range(target - 1):
        prev = prev.next
    if prev.next is not None:
        prev.next = prev.next.next
    return head
