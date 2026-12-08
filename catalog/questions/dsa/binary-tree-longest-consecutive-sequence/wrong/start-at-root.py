def longest_consecutive(root):
    # Wrong: only the run that starts at the root is measured.
    def run_from(node):
        best = 1
        for child in (node.left, node.right):
            if child is not None and child.val == node.val + 1:
                best = max(best, 1 + run_from(child))
        return best

    return run_from(root)
