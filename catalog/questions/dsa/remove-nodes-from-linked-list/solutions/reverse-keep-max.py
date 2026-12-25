def turn_round(head):
    # Turn every link round, so the last node comes first.
    turned = None
    node = head
    while node is not None:
        following = node.next
        node.next = turned
        turned = node
        node = following
    return turned


def remove_nodes(head):
    # Walk back from the last node. largest is the largest value after node, 0 when there is none.
    kept = None
    largest = 0
    node = turn_round(head)
    while node is not None:
        following = node.next
        if node.val >= largest:
            largest = node.val
            # Put the node at the front of the kept list.
            node.next = kept
            kept = node
        node = following
    return kept
