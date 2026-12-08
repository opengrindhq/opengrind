def minimum_abs_difference(arr: list[int]) -> list[list[int]]:
    values = sorted(arr)
    gaps = [values[i + 1] - values[i] for i in range(len(values) - 1)]
    best = min(gaps)
    return [[values[i], values[i + 1]] for i in range(len(gaps)) if gaps[i] == best]
