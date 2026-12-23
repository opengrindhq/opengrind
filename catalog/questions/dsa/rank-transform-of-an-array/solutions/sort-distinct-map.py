def array_rank_transform(arr):
    ordered = sorted(set(arr))  # each value once, smallest first
    ranks = {}
    for value in ordered:
        numbered = len(ranks)  # exactly the values smaller than this one
        rank = 1 + numbered
        ranks[value] = rank
    result = []
    for number in arr:
        result.append(ranks[number])
    return result
