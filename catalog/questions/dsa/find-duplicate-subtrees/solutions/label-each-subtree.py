import sys
from collections import Counter


def find_duplicate_subtrees(root: TreeNode) -> list[TreeNode]:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    # Each distinct subtree gets a number; 0 stands for a missing child.
    numbers = {}
    seen = Counter()
    answer = []

    def label(node):
        if node is None:
            return 0
        key = (node.val, label(node.left), label(node.right))
        number = numbers.setdefault(key, len(numbers) + 1)
        seen[number] += 1
        if seen[number] == 2:
            answer.append(node)
        return number

    label(root)
    return answer
