def longest_consecutive(root):
    def run_from(node):
        # Length of the longest run that starts at node and goes down.
        best = 1
        for child in (node.left, node.right):
            if child is not None and child.val == node.val + 1:
                best = max(best, 1 + run_from(child))
        return best

    nodes = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        nodes.append(node)
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    return max((run_from(node) for node in nodes), default=0)
