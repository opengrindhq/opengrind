def max_k_indexes(arr: list[int], k: int) -> list[int]:
    res = []
    for i, value in enumerate(arr):
        larger = set()
        for other in arr:
            if other > value:
                larger.add(other)
        if len(larger) < k:
            res.append(i)
    return res
