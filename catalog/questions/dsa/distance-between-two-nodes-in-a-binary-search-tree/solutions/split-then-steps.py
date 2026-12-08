def bst_distance(root, node1: int, node2: int) -> int:
    low, high = min(node1, node2), max(node1, node2)
    split = root
    # The first node whose value lies between the two keys is where their paths part.
    while not (low <= split.val <= high):
        split = split.left if split.val > high else split.right
    total = 0
    for key in (low, high):
        cur = split
        while cur.val != key:
            cur = cur.left if key < cur.val else cur.right
            total += 1
    return total
