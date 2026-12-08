def plus_one(head):
    # Wrong on purpose: carries one place only.
    nodes = []
    node = head
    while node is not None:
        nodes.append(node)
        node = node.next
    last = nodes[-1]
    last.val += 1
    if last.val == 10:
        last.val = 0
        if len(nodes) > 1:
            nodes[-2].val += 1
        else:
            return ListNode(1, last)
    return head
