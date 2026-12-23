def array_rank_transform(arr):
    result = []
    for value in arr:
        below = set()  # the distinct values smaller than this one
        for other in arr:
            if other < value:
                below.add(other)
        rank = 1 + len(below)
        result.append(rank)
    return result
