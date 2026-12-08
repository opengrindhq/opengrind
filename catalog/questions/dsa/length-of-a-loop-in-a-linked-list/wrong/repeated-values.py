def loop_length(head: ListNode) -> int:
    # Wrong on purpose: treats a repeated value as the start of a loop.
    seen = {}
    node = head
    step = 0
    while node:
        if node.val in seen:
            return step - seen[node.val]
        seen[node.val] = step
        node = node.next
        step += 1
    return 0
