def max_k_indexes(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: k is applied to elements, so repeated values use up slots.
    ranked = sorted(arr, reverse=True)
    slots = ranked[:k]
    threshold = slots[-1]
    res = []
    for i, value in enumerate(arr):
        if value >= threshold:
            res.append(i)
    return res
