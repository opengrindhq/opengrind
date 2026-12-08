def k_concatenation_max_sum(arr: list[int], k: int) -> int:
    # Wrong on purpose: never looks past two copies.
    values = arr if k == 1 else arr + arr
    best = current = 0
    for x in values:
        current = max(0, current + x)
        best = max(best, current)
    return best % (10**9 + 7)
