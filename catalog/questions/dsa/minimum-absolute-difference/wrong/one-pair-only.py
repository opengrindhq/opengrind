def minimum_abs_difference(arr: list[int]) -> list[list[int]]:
    # Wrong on purpose: returns only the first closest pair, even when several pairs tie.
    values = sorted(arr)
    gaps = [values[i + 1] - values[i] for i in range(len(values) - 1)]
    best = min(gaps)
    i = gaps.index(best)
    return [[values[i], values[i + 1]]]
