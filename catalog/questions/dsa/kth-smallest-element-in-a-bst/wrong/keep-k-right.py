def kth_smallest(root, k: int) -> int:
    # Wrong on purpose: going right keeps the same k, forgetting the values already passed.
    def size(node):
        if node is None:
            return 0
        return 1 + size(node.left) + size(node.right)

    def find(node, k):
        if node is None:
            return None
        left = size(node.left)
        if k <= left:
            return find(node.left, k)
        if k == left + 1:
            return node.val
        return find(node.right, k)

    return find(root, k)
