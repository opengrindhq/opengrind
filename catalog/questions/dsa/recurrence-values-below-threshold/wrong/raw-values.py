def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    # Wrong on purpose: returns the entries of a that are at most k, and never works out a running value.
    return [x for x in a if x <= k]
