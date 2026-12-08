import sys


def find_duplicate_subtrees(root: TreeNode) -> list[TreeNode]:
    # Wrong on purpose: a subtree is its values in preorder, with no marks where a child is missing.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    counts = {}
    answer = []

    def preorder(node):
        if node is None:
            return []
        return [node.val] + preorder(node.left) + preorder(node.right)

    def visit(node):
        if node is None:
            return
        key = tuple(preorder(node))
        counts[key] = counts.get(key, 0) + 1
        if counts[key] == 2:
            answer.append(node)
        visit(node.left)
        visit(node.right)

    visit(root)
    return answer
