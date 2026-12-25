def remove_nodes(head):
    # Turn every link round, so the walk can start at the last node.
    turned = None
    node = head
    while node is not None:
        following = node.next
        node.next = turned
        turned = node
        node = following
    # Walk back from the last node. largest is the largest value after node, 0 when there is none.
    kept = None
    largest = 0
    node = turned
    while node is not None:
        following = node.next
        if node.val >= largest:
            largest = node.val
            # Put the node at the front of the kept list.
            node.next = kept
            kept = node
        node = following
    return kept
