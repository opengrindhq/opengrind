def max_path_sum_between_leaves(root):
    # paths: for each leaf, its root path, the nodes from the root down to it.
    paths = []
    trail = []

    def walk(node):
        trail.append(node)
        if node.left is None and node.right is None:
            paths.append(list(trail))
        else:
            if node.left is not None:
                walk(node.left)
            if node.right is not None:
                walk(node.right)
        trail.pop()

    walk(root)
    best = -1
    for i in range(len(paths)):
        for j in range(i + 1, len(paths)):
            a, b = paths[i], paths[j]
            k = 0
            while k < min(len(a), len(b)) and a[k] is b[k]:
                k += 1
            # top: the lowest node both root paths share. It is the highest node on the path between the leaves.
            top = a[k - 1]
            total = top.val + sum(node.val for node in a[k:]) + sum(node.val for node in b[k:])
            best = max(best, total)
    return best
