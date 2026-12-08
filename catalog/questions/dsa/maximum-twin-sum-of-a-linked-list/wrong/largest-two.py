def pair_sum(head: ListNode) -> int:
    # Wrong on purpose: adds the two largest values, whether or not they are twins.
    values = []
    node = head
    while node:
        values.append(node.val)
        node = node.next
    top = sorted(values, reverse=True)
    return top[0] + top[1]
