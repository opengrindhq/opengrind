def kth_largest_perfect_subtree(root: TreeNode, k: int) -> int:
    # Breadth-first order puts every parent before its children, so reading it backwards handles children first.
    order = [root]
    for node in order:
        if node.left is not None:
            order.append(node.left)
        if node.right is not None:
            order.append(node.right)
    height = {}  # id(node) -> height of that subtree if it is perfect, else -1
    sizes = []
    for node in reversed(order):
        if node.left is None and node.right is None:
            h = 0
        elif (node.left is not None and node.right is not None
              and height[id(node.left)] >= 0 and height[id(node.left)] == height[id(node.right)]):
            h = height[id(node.left)] + 1
        else:
            h = -1
        height[id(node)] = h
        if h >= 0:
            sizes.append((1 << (h + 1)) - 1)
    sizes.sort(reverse=True)
    return sizes[k - 1] if k <= len(sizes) else -1
