def find_closest_leaf(root, k):
    # Wrong on purpose: returns the first leaf the outward search reaches, not the smallest on a tie.
    parent = {}
    target = None
    stack = [root]
    while stack:
        node = stack.pop()
        if node.val == k:
            target = node
        for child in (node.left, node.right):
            if child is not None:
                parent[id(child)] = node
                stack.append(child)
    seen = {id(target)}
    queue = [target]
    for node in queue:
        if node.left is None and node.right is None:
            return node.val
        for near in (parent.get(id(node)), node.left, node.right):
            if near is not None and id(near) not in seen:
                seen.add(id(near))
                queue.append(near)
