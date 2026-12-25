def insert_greatest_common_divisors(head: ListNode) -> ListNode:
    node = head
    while node and node.next:
        nxt = node.next
        a, b = node.val, nxt.val
        while b:
            left = a % b  # what stays of a after cutting b off as often as it fits
            a, b = b, left
        middle = ListNode(a, nxt)
        node.next = middle
        node = nxt  # past the new node, to the next original one
    return head
