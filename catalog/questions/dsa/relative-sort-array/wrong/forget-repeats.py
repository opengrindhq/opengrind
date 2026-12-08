def relative_sort_array(arr1, arr2):
    # Wrong on purpose: each value found in arr2 is written out only once.
    present = set(arr1)
    rank = {v: i for i, v in enumerate(arr2)}
    inside = [v for v in arr2 if v in present]
    outside = sorted(v for v in arr1 if v not in rank)
    return inside + outside
