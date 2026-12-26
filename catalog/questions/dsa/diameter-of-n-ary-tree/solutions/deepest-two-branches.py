def diameter(root):
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        stack.extend(node.children)
    height = {}
    best = 0
    # Parents come before their children in `order`, so walking it backwards handles children first.
    for node in reversed(order):
        first = second = 0
        for child in node.children:
            branch = height[id(child)] + 1
            if branch > first:
                first, second = branch, first
            elif branch > second:
                second = branch
        height[id(node)] = first
        # bend: the longest path whose highest node is this one.
        bend = first + second
        best = max(best, bend)
    return best
