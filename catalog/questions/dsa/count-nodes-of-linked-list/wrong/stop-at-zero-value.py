def count_nodes(head):
    # Wrong on purpose: tests the value as well as the node, so a node holding zero ends the count.
    count = 0
    node = head
    while node is not None and node.val:
        count += 1
        node = node.next
    return count
