def max_min_interval_score(values: list[int]) -> list[int]:
    n = len(values)
    # The interval from the smallest to the largest value takes in all n; one far away takes in none.
    return [n, -n]
