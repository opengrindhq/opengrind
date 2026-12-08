def count_valid_thresholds(complexities: list[int], a: int, b: int) -> int:
    # a is implied by b, since a = N - b.
    values = sorted(complexities)
    return values[b] - values[b - 1]
