def pair_sum(head: ListNode) -> int:
    # Wrong on purpose: only the outside pair is summed.
    values = []
    node = head
    while node:
        values.append(node.val)
        node = node.next
    return values[0] + values[-1]
