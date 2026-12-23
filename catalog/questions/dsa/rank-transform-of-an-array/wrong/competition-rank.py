def array_rank_transform(arr):
    result = []
    for value in arr:
        below = []
        for other in arr:
            if other < value:
                below.append(other)  # Wrong on purpose: a repeat counts again, so later ranks are pushed up.
        rank = 1 + len(below)
        result.append(rank)
    return result
