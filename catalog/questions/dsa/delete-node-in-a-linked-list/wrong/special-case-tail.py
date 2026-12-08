def delete_node(node):
    if node.next.next is None:
        node.next = None
    else:
        node.val = node.next.val
        node.next = node.next.next
