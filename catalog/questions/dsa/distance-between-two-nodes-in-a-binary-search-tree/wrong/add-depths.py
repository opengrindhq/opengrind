def bst_distance(root, node1: int, node2: int) -> int:
    # Wrong on purpose: add each key's depth from the root.
    def depth(key):
        steps = 0
        cur = root
        while cur.val != key:
            cur = cur.left if key < cur.val else cur.right
            steps += 1
        return steps
    return depth(node1) + depth(node2)
