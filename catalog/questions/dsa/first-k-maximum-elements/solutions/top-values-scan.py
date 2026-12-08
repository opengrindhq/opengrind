def max_k_indexes(arr: list[int], k: int) -> list[int]:
    top = set(sorted(set(arr), reverse=True)[:k])
    return [i for i, v in enumerate(arr) if v in top]
