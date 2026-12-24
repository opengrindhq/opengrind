def delete_node(node):
    current = node
    while current.next.next is not None:
        current.val = current.next.val
        current = current.next
    current.val = current.next.val
    current.next = None
