def count_odds(low: int, high: int) -> int:
    return sum(1 for x in range(low, high + 1) if x % 2 == 1)
