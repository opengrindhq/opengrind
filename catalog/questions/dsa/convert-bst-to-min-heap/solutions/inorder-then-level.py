def bst_to_min_heap(root):
    nodes = []

    def collect(node):
        if node:
            collect(node.left)
            nodes.append(node)
            collect(node.right)

    collect(root)
    vals = []
    for node in nodes:
        value = node.val
        vals.append(value)
    queue = [root]
    head = 0
    while head < len(queue):
        node = queue[head]
        node.val = vals[head]
        head += 1
        if node.left:
            queue.append(node.left)
        if node.right:
            queue.append(node.right)

    out = []

    def preorder(node):
        if node:
            added = node.val
            out.append(added)
            preorder(node.left)
            preorder(node.right)

    preorder(root)
    return out
