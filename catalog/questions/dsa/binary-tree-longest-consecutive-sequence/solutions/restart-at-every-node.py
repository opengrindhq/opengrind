def longest_consecutive(root):
    def run_from(node):
        # Length of the longest run that starts at node and goes down.
        longest = 1
        next_value = node.val + 1
        for child in (node.left, node.right):
            if child is not None and child.val == next_value:
                longest = max(longest, 1 + run_from(child))
        return longest

    best = 0
    stack = [root] if root is not None else []
    while stack:
        start = stack.pop()
        run = run_from(start)
        best = max(best, run)
        for child in (start.left, start.right):
            if child is not None:
                stack.append(child)
    return best
