def count_nodes(head):
    # Wrong on purpose: starts counting at one, so an empty list reports one node.
    count = 1
    node = head
    while node is not None and node.next is not None:
        count += 1
        node = node.next
    return count
