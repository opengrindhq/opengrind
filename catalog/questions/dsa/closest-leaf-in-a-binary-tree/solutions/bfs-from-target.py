def find_closest_leaf(root, k):
    # Link each node to its parent, so the search can go up as well as down.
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
    level = [target]
    while True:
        leaves = [n.val for n in level if n.left is None and n.right is None]
        if leaves:
            return min(leaves)
        nxt = []
        for node in level:
            for near in (node.left, node.right, parent.get(id(node))):
                if near is not None and id(near) not in seen:
                    seen.add(id(near))
                    nxt.append(near)
        level = nxt
