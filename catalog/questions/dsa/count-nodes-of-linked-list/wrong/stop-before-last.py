def count_nodes(head):
    # Wrong on purpose: asks whether there is a next node, so the last node is never counted.
    if head is None:
        return 0
    count = 0
    node = head
    while node.next is not None:
        count += 1
        node = node.next
    return count
