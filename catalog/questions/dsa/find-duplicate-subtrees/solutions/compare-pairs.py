import sys


def find_duplicate_subtrees(root: TreeNode) -> list[TreeNode]:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))

    def same(a, b):
        # Two missing children match; a node never matches a missing child.
        return a is b or bool(a and b and a.val == b.val and same(a.left, b.left) and same(a.right, b.right))

    # Every node, level by level: the list grows while it is walked.
    nodes = [root]
    for each in nodes:
        nodes += [child for child in (each.left, each.right) if child]
    answer = []
    for i, node in enumerate(nodes):
        # The first earlier node with the same subtree, or -1.
        match = next((j for j in range(i) if same(node, nodes[j])), -1)
        reported = match >= 0 and any(same(node, kept) for kept in answer)
        if match >= 0 and not reported:
            answer.append(node)
    return answer
