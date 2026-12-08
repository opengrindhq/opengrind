def mct_from_leaf_values(arr):
    # Wrong on purpose: the leaves are joined in order, each new one to everything already joined on its left.
    largest = arr[0]
    total = 0
    for x in arr[1:]:
        total += largest * x
        largest = max(largest, x)
    return total
