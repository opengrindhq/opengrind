def count_odds(low: int, high: int) -> int:
    # Wrong on purpose: halves each end and subtracts, as if an odd end were even.
    return high // 2 - low // 2
