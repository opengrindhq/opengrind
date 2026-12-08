def array_rank_transform(arr):
    ranks = {}
    for value in sorted(set(arr)):
        ranks[value] = len(ranks) + 1
    return [ranks[value] for value in arr]
