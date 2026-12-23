def loop_length(head: ListNode) -> int:
    first_step = {}
    node = head
    step = 0
    while node is not None:
        if node in first_step:
            first = first_step[node]
            length = step - first
            return length
        first_step[node] = step
        node = node.next
        step += 1
    return 0
