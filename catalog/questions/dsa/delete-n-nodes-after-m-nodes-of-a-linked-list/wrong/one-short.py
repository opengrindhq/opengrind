def delete_nodes(head: ListNode, m: int, n: int) -> ListNode:
    node = head
    while node:
        for _ in range(m - 1):
            if node.next is None:
                return head
            node = node.next
        cut = node.next
        for _ in range(n - 1):
            if cut is None:
                break
            cut = cut.next
        node.next = cut
        node = cut
    return head
