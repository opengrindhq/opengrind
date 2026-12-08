def middle_node(head):
    # Wrong on purpose: the walk rounds the half-count up.
    count = 0
    node = head
    while node is not None:
        count += 1
        node = node.next
    node = head
    for _ in range((count + 1) // 2):
        node = node.next
    return node
