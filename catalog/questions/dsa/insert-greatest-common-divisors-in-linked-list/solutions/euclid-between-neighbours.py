def insert_greatest_common_divisors(head: ListNode) -> ListNode:
    def divisor(a: int, b: int) -> int:
        while b:
            a, b = b, a % b
        return a

    node = head
    while node and node.next:
        nxt = node.next
        node.next = ListNode(divisor(node.val, nxt.val), nxt)
        node = nxt
    return head
