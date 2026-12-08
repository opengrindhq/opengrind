def mct_from_leaf_values(arr):
    # Wrong on purpose: the smallest leaf always joins its right neighbour (its left one if it is last).
    leaves = list(arr)
    total = 0
    while len(leaves) > 1:
        i = leaves.index(min(leaves))
        j = i + 1 if i + 1 < len(leaves) else i - 1
        total += leaves[i] * leaves[j]
        leaves.pop(i)
    return total
