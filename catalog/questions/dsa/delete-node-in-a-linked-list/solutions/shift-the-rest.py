def delete_node(node):
    while node.next.next is not None:
        node.val = node.next.val
        node = node.next
    node.val = node.next.val
    node.next = None
