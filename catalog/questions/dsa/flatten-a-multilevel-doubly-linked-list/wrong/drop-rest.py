def flatten(head):
    # Wrong on purpose: hooks each child list in after its node, but the node's old next is lost.
    node = head
    while node is not None:
        if node.child is not None:
            node.next = node.child
            node.child.prev = node
            node.child = None
        node = node.next
    return head
