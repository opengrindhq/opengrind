def delete_nodes(head: ListNode, m: int, n: int) -> ListNode:
    node = head
    while node:
        # Walk to the last of the next m nodes to keep.
        kept = 1
        while kept < m and node.next:
            node = node.next
            kept += 1
        # Link that node past the next n nodes. The next round starts where the link lands.
        cut = node.next
        for _ in range(n):
            if cut is None:
                break
            cut = cut.next
        node.next = cut
        node = cut
    return head
