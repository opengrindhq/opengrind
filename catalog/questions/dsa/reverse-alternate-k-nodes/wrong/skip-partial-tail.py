def reverse_alternate_k(head: ListNode, k: int) -> ListNode:
    # Wrong on purpose: a short last block is left alone, even when it is its turn to be reversed.
    dummy = ListNode(0, head)
    tail = dummy
    node = head
    while node:
        probe, count = node, 0
        while probe and count < k:
            probe = probe.next
            count += 1
        if count < k:
            tail.next = node
            break
        block_first = node
        prev = None
        for _ in range(k):
            nxt = node.next
            node.next = prev
            prev = node
            node = nxt
        tail.next = prev
        block_first.next = node
        tail = block_first
        for _ in range(k):
            if node is None:
                break
            tail = node
            node = node.next
    return dummy.next
