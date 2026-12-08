def relative_sort_array(arr1, arr2):
    # Wrong on purpose: leftover values keep their input order instead of ascending order.
    rank = {v: i for i, v in enumerate(arr2)}
    inside = sorted((v for v in arr1 if v in rank), key=lambda v: rank[v])
    outside = [v for v in arr1 if v not in rank]
    return inside + outside
