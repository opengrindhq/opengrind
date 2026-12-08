def delete_middle(head: ListNode) -> ListNode:
    size = 0
    node = head
    while node:
        size += 1
        node = node.next
    middle = size // 2
    if middle == 0:
        return head.next
    prev = head
    for _ in range(middle - 1):
        prev = prev.next
    prev.next = prev.next.next
    return head
