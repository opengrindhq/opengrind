def reverse_alternate_k(head: ListNode, k: int) -> ListNode:
    # Wrong on purpose: every block of k nodes is reversed, none is left alone.
    dummy = ListNode(0, head)
    tail = dummy
    node = head
    while node:
        block_first = node
        prev = None
        count = 0
        while node and count < k:
            nxt = node.next
            node.next = prev
            prev = node
            node = nxt
            count += 1
        tail.next = prev
        block_first.next = node
        tail = block_first
    return dummy.next
