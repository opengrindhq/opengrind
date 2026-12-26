def reverse_alternate_k(head: ListNode, k: int) -> ListNode:
    dummy = ListNode(0, head)
    tail = dummy
    node = head
    while node:
        # Reverse the next block of up to k nodes, then join it on both sides.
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
        # Step over the next block of up to k nodes: its links stay.
        count = 0
        while node and count < k:
            tail = node
            node = node.next
            count += 1
    return dummy.next
