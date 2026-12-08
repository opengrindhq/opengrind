def connect(root):
    start = root
    while start:
        first = None
        prev = None
        node = start
        while node:
            for child in (node.left, node.right):
                if not child:
                    continue
                if prev:
                    prev.next = child
                else:
                    first = child
                prev = child
            node = node.next
        start = first
    return root
