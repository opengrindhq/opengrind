import sys


def find_duplicate_subtrees(root: TreeNode) -> list[TreeNode]:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    nodes = []

    def collect(node):
        if node is not None:
            nodes.append(node)
            collect(node.left)
            collect(node.right)

    def same(a, b):
        if a is None or b is None:
            return a is b
        return a.val == b.val and same(a.left, b.left) and same(a.right, b.right)

    collect(root)
    answer = []
    for i, node in enumerate(nodes):
        has_match = any(same(node, nodes[j]) for j in range(i))
        if has_match and not any(same(node, reported) for reported in answer):
            answer.append(node)
    return answer
