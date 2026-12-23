def delete_middle(head: ListNode) -> ListNode:
    size = 0
    node = head
    while node:
        size += 1
        node = node.next
    middle = size // 2
    if middle == 0:  # one node: the middle is the head itself
        return head.next
    steps = middle - 1  # from head, this many links lead to the node before the middle
    prev = head
    for step in range(1, steps + 1):
        prev = prev.next
    prev.next = prev.next.next
    return head
