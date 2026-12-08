def delete_nodes(head: ListNode, m: int, n: int) -> ListNode:
    kept = []
    node = head
    while node:
        for _ in range(m):
            if node is None:
                break
            kept.append(node.val)
            node = node.next
        for _ in range(n):
            if node is None:
                break
            node = node.next
    dummy = ListNode()
    tail = dummy
    for value in kept:
        tail.next = ListNode(value)
        tail = tail.next
    return dummy.next
