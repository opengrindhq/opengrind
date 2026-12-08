def multiply_lists(first: ListNode, second: ListNode) -> ListNode:
    a = 0
    while first:
        a = a * 10 + first.val
        first = first.next
    b = 0
    while second:
        b = b * 10 + second.val
        second = second.next
    head = None
    for ch in reversed(str(a * b)):
        head = ListNode(int(ch), head)
    return head
