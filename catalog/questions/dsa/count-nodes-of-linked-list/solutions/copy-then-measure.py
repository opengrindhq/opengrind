def count_nodes(head):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    return len(values)
