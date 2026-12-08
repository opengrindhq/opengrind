def swap_pairs(head: ListNode) -> ListNode:
    dummy = ListNode(0, head)
    front = dummy
    while front.next and front.next.next:
        first = front.next
        second = first.next
        first.next = second.next
        second.next = first
        front.next = second
        # The first node of the pair is now its last one, so the next pair hangs from it.
        front = first
    return dummy.next
