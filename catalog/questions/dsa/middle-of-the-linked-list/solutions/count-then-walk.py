def middle_node(head):
    count = 0
    node = head
    while node is not None:
        count += 1
        node = node.next
    steps = count // 2  # from the head, this many links lead to the middle
    node = head
    for step in range(1, steps + 1):
        node = node.next
    return node
