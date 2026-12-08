def insert_greatest_common_divisors(head: ListNode) -> ListNode:
    # Wrong on purpose: the divisor is found with one remainder step, never repeated.
    node = head
    while node and node.next:
        nxt = node.next
        a, b = node.val, nxt.val
        r = a % b
        g = b if r == 0 else r
        node.next = ListNode(g, nxt)
        node = nxt
    return head
