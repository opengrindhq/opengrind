def bst_distance(root, node1: int, node2: int) -> int:
    # Wrong on purpose: count the steps from the root to each key and add the two counts.
    def depth(key):
        cur = root
        steps = 0
        while cur.val != key:
            cur = cur.left if key < cur.val else cur.right
            steps += 1
        return steps
    first = depth(node1)
    second = depth(node2)
    total = first + second
    return total
