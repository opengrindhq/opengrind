def connect(root):
    # Wrong on purpose: links the two children of each node, but never the children of neighbouring parents.
    leftmost = root
    while leftmost and leftmost.left:
        node = leftmost
        while node:
            node.left.next = node.right
            node = node.next
        leftmost = leftmost.left
    return root
