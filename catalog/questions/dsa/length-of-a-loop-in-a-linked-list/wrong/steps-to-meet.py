def loop_length(head: ListNode) -> int:
    # Wrong on purpose: returns how many steps the pointers took to meet, not the length of the loop.
    slow = fast = head
    steps = 0
    while fast and fast.next:
        slow = slow.next
        fast = fast.next.next
        steps += 1
        if slow is fast:
            return steps
    return 0
