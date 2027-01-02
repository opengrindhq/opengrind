def max_k_indexes(arr: list[int], k: int) -> list[int]:
    distinct = set(arr)
    ordered = sorted(distinct, reverse=True)
    top = set(ordered[:k])
    res = []
    for i, value in enumerate(arr):
        if value in top:
            res.append(i)
    return res
