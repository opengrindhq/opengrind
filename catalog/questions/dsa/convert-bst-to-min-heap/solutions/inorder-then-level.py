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
        vals.append(node.val)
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
            out.append(node.val)
            preorder(node.left)
            preorder(node.right)

    preorder(root)
    return out
