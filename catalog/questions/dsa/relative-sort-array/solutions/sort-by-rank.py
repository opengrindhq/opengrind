def relative_sort_array(arr1, arr2):
    rank = {v: i for i, v in enumerate(arr2)}
    last = len(arr2)
    ranked = []
    for v in arr1:
        # A value that arr2 never names ranks after every value it does.
        r = rank.get(v, last)
        ranked.append((r, v))
    # Pairs compare by rank first, then by value, so the leftover values come out in ascending order.
    by_rank = sorted(ranked)
    return [v for _, v in by_rank]
