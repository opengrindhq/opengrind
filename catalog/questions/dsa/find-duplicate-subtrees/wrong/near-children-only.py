import sys


def find_duplicate_subtrees(root: TreeNode) -> list[TreeNode]:
    # Wrong on purpose: a subtree is described by its value and its children's values, nothing deeper.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    counts = {}
    answer = []

    def visit(node):
        if node is None:
            return
        key = (node.val, node.left.val if node.left else None, node.right.val if node.right else None)
        counts[key] = counts.get(key, 0) + 1
        if counts[key] == 2:
            answer.append(node)
        visit(node.left)
        visit(node.right)

    visit(root)
    return answer
