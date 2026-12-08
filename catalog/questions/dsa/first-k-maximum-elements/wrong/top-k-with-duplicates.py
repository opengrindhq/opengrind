def max_k_indexes(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: k is applied to elements, so repeated values use up slots.
    threshold = sorted(arr, reverse=True)[:k][-1]
    return [i for i, v in enumerate(arr) if v >= threshold]
