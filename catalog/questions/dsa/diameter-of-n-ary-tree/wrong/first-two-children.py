# Wrong on purpose: at each node, only the first two children's branches are combined.
def diameter(root):
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        stack.extend(node.children)
    height = {}
    best = 0
    for node in reversed(order):
        branches = [height[id(child)] + 1 for child in node.children]
        height[id(node)] = max(branches, default=0)
        first_two = (branches + [0, 0])[:2]
        best = max(best, first_two[0] + first_two[1])
    return best
