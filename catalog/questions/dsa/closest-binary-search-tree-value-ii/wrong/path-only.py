def closest_k_values(root, target, k):
    # Wrong on purpose: only the values on the search path down to the target are considered.
    seen = []
    node = root
    while node:
        seen.append(node.val)
        node = node.left if target < node.val else node.right
    seen.sort(key=lambda v: abs(v - target))
    return seen[:k]
