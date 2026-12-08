def count_odds(low: int, high: int) -> int:
    # Wrong on purpose: takes half of the length of the range, which misses an extra odd when both ends are odd.
    return (high - low + 1) // 2
