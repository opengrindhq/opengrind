def swap_pairs(head: ListNode) -> ListNode:
    # Wrong on purpose: the front pointer lands on the pair's first node, which is now in front of the pair.
    dummy = ListNode(0, head)
    front = dummy
    while front.next and front.next.next:
        first = front.next
        second = first.next
        first.next = second.next
        second.next = first
        front.next = second
        front = second
    return dummy.next
