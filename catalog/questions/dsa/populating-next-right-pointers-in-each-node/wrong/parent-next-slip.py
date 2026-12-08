def connect(root):
    # Wrong on purpose: the right child points at the next parent, not at that parent's left child.
    leftmost = root
    while leftmost and leftmost.left:
        node = leftmost
        while node:
            node.left.next = node.right
            if node.next:
                node.right.next = node.next
            node = node.next
        leftmost = leftmost.left
    return root
