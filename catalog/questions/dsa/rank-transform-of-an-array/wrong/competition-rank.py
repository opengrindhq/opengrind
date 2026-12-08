def array_rank_transform(arr):
    # Wrong on purpose: counts every smaller element, so repeats push later ranks up.
    return [1 + sum(1 for other in arr if other < value) for value in arr]
