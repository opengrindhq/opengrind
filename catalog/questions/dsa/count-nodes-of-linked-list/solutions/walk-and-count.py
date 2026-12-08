def count_nodes(head):
    count = 0
    node = head
    while node is not None:
        count += 1
        node = node.next
    return count
