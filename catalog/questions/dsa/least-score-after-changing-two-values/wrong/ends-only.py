def least_score(values: list[int]) -> int:
    # Wrong on purpose: only the two smallest or the two largest values are ever changed.
    ordered = sorted(values)
    n = len(ordered)
    return min(ordered[n - 3] - ordered[0], ordered[n - 1] - ordered[2])
