def insert_greatest_common_divisors(head: ListNode) -> ListNode:
    if head.next is None:
        return head  # no pair, so no gap to fill
    node = head
    while node.next:
        nxt = node.next
        # 1 divides everything, so the loop always stops on a common divisor.
        for piece in range(min(node.val, nxt.val), 0, -1):
            over1, over2 = node.val % piece, nxt.val % piece
            if over1 == 0 and over2 == 0:
                break
        middle = ListNode(piece, nxt)
        node.next = middle
        node = nxt  # past the new node, to the next original one
    return head
