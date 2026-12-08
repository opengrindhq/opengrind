def delete_node(node):
    following = node.next
    node.val = following.val
    node.next = following.next
