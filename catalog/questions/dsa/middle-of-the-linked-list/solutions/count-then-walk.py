def middle_node(head):
    count = 0
    node = head
    while node is not None:
        count += 1
        node = node.next
    node = head
    for _ in range(count // 2):
        node = node.next
    return node
